using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Display text only. Keys never identify RFID/OPC values, input contents or inspection selections.
public sealed record UiTextEntry(string Key, string English, string? Vietnamese, string Description);

public sealed class UiTextCatalog
{
    private sealed record Document(List<UiTextEntry> Entries);
    private sealed record TextBinding(string Key, string TextKey, string Source, string? LegacyTextKey = null);
    private sealed record BindingDocument(List<TextBinding> Bindings);
    private sealed record Rule(string English, string Vietnamese, Regex Pattern, int ArgumentCount, int LiteralLength);
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private static readonly Regex Argument = new(@"\{(\d+)\}", RegexOptions.CultureInvariant);
    // Preserve existing translation files while replacing retired identifier labels at display time.
    private static readonly Regex LegacyWorkstationName = new(
        @"\bIssue\s+ID\b(?:\s*\(\s*System\s+ID\s*\))?|\bSystem\s+ID\b|\bVấn\s+đề\s+ID\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Lazy<IReadOnlyList<TextBinding>> Bindings = new(ReadBindings);
    private static readonly Lazy<HashSet<string>> TranslationTargets = new(() =>
        Bindings.Value.Select(binding => Scope(binding.Key)).ToHashSet(StringComparer.Ordinal));
    private readonly Dictionary<string, List<Rule>> _rules = new(StringComparer.Ordinal);
    public IReadOnlyList<string> Notices { get; }
    public string FilePath { get; }

    private UiTextCatalog(string path, List<UiTextEntry> defaults, List<UiTextEntry> active, List<string> notices)
    {
        FilePath = path;
        var originals = defaults.ToDictionary(entry => entry.Key, StringComparer.Ordinal);
        var overrides = active.ToDictionary(entry => entry.Key, StringComparer.Ordinal);
        foreach (var binding in Bindings.Value)
        {
            if (!originals.TryGetValue(binding.TextKey, out var original))
                throw new InvalidDataException("A UI binding references a missing shared text key: " + binding.TextKey);
            // Old per-control overrides remain valid, including different customer translations.
            var entry = overrides.GetValueOrDefault(binding.Key) ?? overrides.GetValueOrDefault(binding.TextKey) ??
                (binding.LegacyTextKey is { } legacyKey ? overrides.GetValueOrDefault(legacyKey) : null) ?? original;
            // Use the shorter caption with old default entries while preserving customized translations.
            if ((binding.Key is "SettingsForm._showMaintenanceCallButton" or
                 "SettingsForm._showMaintenanceCallButton.Hidden") && entry.English == "CALL " + binding.Source)
            {
                entry = entry with
                {
                    English = binding.Source,
                    Vietnamese = entry.Vietnamese == entry.English ? binding.Source : entry.Vietnamese
                };
            }
            if (binding.Key == "MainForm.TeamCallName.Production" && entry.English == "PRODUCTION")
            {
                entry = entry with
                {
                    English = original.English,
                    Vietnamese = entry.Vietnamese == "PRODUCTION" ? original.Vietnamese : entry.Vietnamese
                };
            }
            if (binding.TextKey == "ProductionDashboardForm._heading")
            {
                const string previousHeading = "MIRS | TODAY’S PRODUCTION & DEFECTS";
                entry = entry with
                {
                    English = entry.English == previousHeading ? original.English : entry.English,
                    Vietnamese = entry.Vietnamese is previousHeading or "MIRS | SẢN LƯỢNG VÀ LỖI HÔM NAY"
                        ? original.Vietnamese : entry.Vietnamese
                };
            }
            entry = entry with
            {
                English = LegacyWorkstationName.Replace(entry.English, "WORKSTATION ID"),
                Vietnamese = entry.Vietnamese is null ? null : LegacyWorkstationName.Replace(entry.Vietnamese, "WORKSTATION ID")
            };
            var legacyOverride = entry.Key == binding.Key && binding.Key != binding.TextKey;
            var baseline = legacyOverride ? binding.Source : original.English;
            var validEnglish = ValidText(entry.English, binding.Source);
            var english = validEnglish ? entry.English : baseline;
            // Default/placeholder text preserves each control's existing English wording and spacing.
            if (english == baseline) english = binding.Source;
            var vietnamese = string.IsNullOrWhiteSpace(entry.Vietnamese) || entry.Vietnamese == entry.English
                ? english : entry.Vietnamese;
            if (!ValidText(vietnamese, binding.Source))
            {
                notices.Add($"{entry.Key}: invalid translation placeholders; English is used.");
                vietnamese = english;
            }
            if (!validEnglish) notices.Add($"{entry.Key}: invalid English placeholders; packaged English is used.");
            AddRules(Scope(binding.Key), binding.Source, english, vietnamese);
        }
        // Match specific messages before generic patterns such as "{0} SETTING FAILED - {1}".
        foreach (var rules in _rules.Values)
        {
            var ordered = rules.OrderByDescending(rule => rule.LiteralLength).ToArray();
            rules.Clear();
            rules.AddRange(ordered);
        }
        // Only release-declared UI text is eligible. Old/custom entries cannot translate config data or product titles.
        Notices = notices.Distinct(StringComparer.Ordinal).ToList().AsReadOnly();
    }

    public static string TranslationKeyFor(string targetKey) =>
        Bindings.Value.FirstOrDefault(binding => binding.Key == targetKey)?.TextKey ?? targetKey;

    public static bool IsTranslationTarget(string targetKey) => TranslationTargets.Value.Contains(Scope(targetKey));

    private void AddRules(string scope, string source, string english, string vietnamese)
    {
        if (!_rules.TryGetValue(scope, out var rules)) _rules[scope] = rules = [];
        rules.Add(CreateRule(source, english, vietnamese));
        if (english != source) rules.Add(CreateRule(english, english, vietnamese));
    }

    private static IReadOnlyList<TextBinding> ReadBindings()
    {
        // Embedded, release-owned routing metadata; translators edit only Config/ui-texts.json.
        using var stream = typeof(UiTextCatalog).Assembly.GetManifestResourceStream("MIRS.Localization.UiTextBindings.json")
            ?? throw new InvalidDataException("The UI text binding resource is missing.");
        var bindings = JsonSerializer.Deserialize<BindingDocument>(stream, JsonOptions)?.Bindings;
        if (bindings is null || bindings.Any(binding => binding is null || string.IsNullOrWhiteSpace(binding.Key) ||
                string.IsNullOrWhiteSpace(binding.TextKey) || string.IsNullOrWhiteSpace(binding.Source) ||
                !ValidText(binding.Source, binding.Source)) || bindings.Select(binding => binding.Key).Distinct().Count() != bindings.Count)
            throw new InvalidDataException("Invalid UI text binding resource.");
        return bindings.AsReadOnly();
    }

    // Create once; upgrades, missing keys and malformed edits must never overwrite customer translations.
    public static UiTextCatalog Load(string? root = null)
    {
        var path = Path.Combine(Path.GetFullPath(root ?? AppPaths.Root), "Config", "ui-texts.json");
        var original = DefaultConfiguration.ReadTrustedText("ui-texts.json", root);
        var defaults = Parse(original);
        var active = defaults;
        var notices = new List<string>();
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            if (!File.Exists(path))
            {
                try
                {
                    using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                    stream.Write(Encoding.UTF8.GetBytes(original));
                    stream.Flush(flushToDisk: true);
                }
                catch (IOException) when (File.Exists(path)) { }
            }
            active = Parse(File.ReadAllText(path));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            notices.Add($"UI text file could not be loaded; packaged display text is used. File={path}; Error={error.GetType().Name}.");
        }
        return new(path, defaults, active, notices);
    }

    public string Translate(string scope, string source, string language)
    {
        if (string.IsNullOrEmpty(source) || !_rules.TryGetValue(scope, out var rules)) return source;
        foreach (var rule in rules)
        {
            Match match;
            try { match = rule.Pattern.Match(source); }
            catch (RegexMatchTimeoutException) { return source; }
            if (!match.Success) continue;
            var format = NormalizeLanguage(language) == "vi" ? rule.Vietnamese : rule.English;
            var arguments = Enumerable.Range(0, rule.ArgumentCount)
                .Select(index => (object)match.Groups["p" + index].Value).ToArray();
            try { return string.Format(CultureInfo.InvariantCulture, format, arguments); }
            catch (FormatException) { return source; }
        }
        return source;
    }

    public static string NormalizeLanguage(string? value) =>
        value?.StartsWith("vi", StringComparison.OrdinalIgnoreCase) == true ||
        string.Equals(value, "vn", StringComparison.OrdinalIgnoreCase) ? "vi" : "en";

    private static List<UiTextEntry> Parse(string json)
    {
        var entries = JsonSerializer.Deserialize<Document>(json, JsonOptions)?.Entries;
        if (entries is null || entries.Any(entry => entry is null || string.IsNullOrWhiteSpace(entry.Key) ||
                string.IsNullOrWhiteSpace(entry.English) || !ValidText(entry.English, entry.English)) ||
            entries.Select(entry => entry.Key).Distinct().Count() != entries.Count)
            throw new InvalidDataException("ui-texts.json requires unique Keys and non-empty English text.");
        return entries;
    }

    // First two key components identify a form/control; extra components distinguish states/messages.
    private static string Scope(string key) => string.Join('.', key.Split('.').Take(2));

    private static bool ValidText(string value, string original)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        var expected = Argument.Matches(original).Select(match => match.Groups[1].Value).Distinct().Order().ToArray();
        if (!expected.SequenceEqual(Argument.Matches(value).Select(match => match.Groups[1].Value).Distinct().Order())) return false;
        var indexes = new List<int>();
        foreach (var argument in expected)
        {
            if (!int.TryParse(argument, NumberStyles.None, CultureInfo.InvariantCulture, out var index) || index > 31) return false;
            indexes.Add(index);
        }
        var count = indexes.Count == 0 ? 0 : indexes.Max() + 1;
        try { string.Format(CultureInfo.InvariantCulture, value, new object[count]); return true; }
        catch (FormatException) { return false; }
    }

    private static Rule CreateRule(string source, string english, string vietnamese)
    {
        var pattern = new StringBuilder("^");
        var seen = new HashSet<int>();
        var offset = 0;
        foreach (Match match in Argument.Matches(source))
        {
            pattern.Append(Regex.Escape(source[offset..match.Index]));
            var index = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            pattern.Append(seen.Add(index) ? $"(?<p{index}>.*?)" : $"\\k<p{index}>");
            offset = match.Index + match.Length;
        }
        pattern.Append(Regex.Escape(source[offset..])).Append('$');
        return new(english, vietnamese, new Regex(pattern.ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant,
            TimeSpan.FromMilliseconds(50)), seen.Count == 0 ? 0 : seen.Max() + 1,
            Argument.Replace(source, string.Empty).Length);
    }
}
