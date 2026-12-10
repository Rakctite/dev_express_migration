using System.Net.Sockets;
using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

public static class MesDefectStore
{
    public static async Task CheckPortAsync(MesSettings settings, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMilliseconds(900));
        using var client = new TcpClient();
        await client.ConnectAsync(settings.Server.Trim(), settings.Port, timeout.Token).ConfigureAwait(false);
    }

    public static async Task CheckConnectionAsync(MesSettings settings, CancellationToken cancellationToken = default)
    {
        await using var connection = CreateConnection(settings);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT 1";
        command.CommandTimeout = 5;
        await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
    }

    public static async Task InsertAsync(MesSettings settings, InspectionResult inspection,
        CancellationToken cancellationToken = default)
    {
        await using var connection = CreateConnection(settings);
        await using var command = CreateInsertCommand(connection, inspection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    internal static SqlCommand CreateInsertCommand(SqlConnection connection, InspectionResult inspection)
    {
        var issueCodes = inspection.IssueCodes;
        if (issueCodes.Count is < 1 or > 3 || issueCodes.Any(code => code is < 1 or > 99) ||
            issueCodes.Distinct().Count() != issueCodes.Count)
            throw new ArgumentException("Select one to three different defect codes.", nameof(inspection));

        var command = connection.CreateCommand();
        try
        {
            command.CommandTimeout = 8;
            command.CommandText = """
                INSERT INTO dbo.SIPING_DEFECT
                    (LastID, Season, Model, [Size], LR, LineNum, MachineNum, RobotAB, [Count],
                     ColorCode, InTime, OutTime, WorkstationID, IssueCode1, IssueCode2, IssueCode3)
                VALUES
                    (NULL, NULL, @model, @size, @side, @line, NULL, NULL, NULL,
                     NULL, NULL, NULL, @workstation, @issue1, @issue2, @issue3)
                """;
            AddText(command, "@model", 10, inspection.Model);
            AddText(command, "@size", 4, inspection.Size);
            AddText(command, "@side", 2, inspection.Side);
            AddText(command, "@line", 2, inspection.LineNumber);
            AddText(command, "@workstation", 2, inspection.WorkstationNumber);
            for (var i = 0; i < 3; i++)
                AddText(command, $"@issue{i + 1}", 2,
                    i < issueCodes.Count ? issueCodes[i].ToString("D2", CultureInfo.InvariantCulture) : null);
            return command;
        }
        catch
        {
            command.Dispose();
            throw;
        }
    }

    private static SqlConnection CreateConnection(MesSettings settings)
    {
        if (settings.Port is < 1 or > 65535 || string.IsNullOrWhiteSpace(settings.Server) ||
            string.IsNullOrWhiteSpace(settings.Database) || string.IsNullOrWhiteSpace(settings.UserId))
            throw new ArgumentException("Enter a valid DB Server host, port, database and SQL username.");

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = $"tcp:{settings.Server.Trim()},{settings.Port}",
            InitialCatalog = settings.Database.Trim(),
            UserID = settings.UserId.Trim(),
            Password = settings.Password,
            Encrypt = SqlConnectionEncryptOption.Mandatory,
            TrustServerCertificate = settings.TrustServerCertificate,
            ConnectTimeout = 4,
            ConnectRetryCount = 0,
            PersistSecurityInfo = false,
            ApplicationName = "MDRS"
        };
        return new SqlConnection(builder.ConnectionString);
    }

    private static void AddText(SqlCommand command, string name, int size, string? value)
    {
        var text = value?.Trim().TrimEnd('_');
        if (text?.Length > size)
            throw new ArgumentException($"The value for {name[1..]} exceeds {size} characters.");
        command.Parameters.Add(name, SqlDbType.VarChar, size).Value =
            InspectionProtocol.IsUnavailable(text) ? DBNull.Value : text!;
    }
}
