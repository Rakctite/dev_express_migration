using System.Text;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Domain;

// Assemble ordered RFID payload blocks without mixing bytes from interrupted reads.
public sealed class RfidBlockAssembler
{
    private readonly MemoryStream _buffer = new();
    private int? _lastBlockCounter;

    public void Reset()
    {
        _buffer.SetLength(0);
        _lastBlockCounter = null;
    }

    public bool TryAppend(
        int blockCounter,
        ReadOnlySpan<byte> payload,
        bool isComplete,
        out string? completedText,
        out string error)
    {
        completedText = null;
        error = string.Empty;

        if (payload.Length > 28)
        {
            error = $"RFID payload exceeds 28 bytes: {payload.Length}.";
            Reset();
            return false;
        }

        if (_lastBlockCounter.HasValue)
        {
            // The block counter is one byte and wraps from 255 to 0.
            var expected = (_lastBlockCounter.Value + 1) & 0xFF;
            if (blockCounter != expected)
            {
                error = $"RFID block sequence error. Expected {expected}, received {blockCounter}.";
                Reset();
                return false;
            }
        }

        _buffer.Write(payload);
        _lastBlockCounter = blockCounter;

        if (!isComplete)
        {
            return true;
        }

        completedText = Encoding.ASCII.GetString(_buffer.ToArray()).TrimEnd('\0', ' ');
        Reset();
        return true;
    }
}
