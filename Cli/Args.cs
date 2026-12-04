using DataConverter.Formats;

namespace DataConverter.Cli;

public sealed class Args
{
    public List<string> Positional { get; } = new();
    public Dictionary<string, string> Flags { get; } = new(StringComparer.Ordinal);
    public bool Sanitize { get; private set; }

    public static Args Parse(string[] raw)
    {
        var result = new Args();

        for (var i = 0; i < raw.Length; i++)
        {
            if (!raw[i].StartsWith("--", StringComparison.Ordinal))
            {
                result.Positional.Add(raw[i]);
                continue;
            }

            var name = raw[i][2..];

            if (name is "sanitize")
            {
                result.Sanitize = true;
                continue;
            }

            if (name is "show")
            {
                result.Flags[name] = "1";
                continue;
            }

            if (i + 1 >= raw.Length)
                throw new ArgumentException($"У параметра --{name} нет значения.");

            result.Flags[name] = raw[++i];
        }

        return result;
    }

    public string? Get(string name) => Flags.GetValueOrDefault(name);

    public FormatOptions ToOptions()
    {
        var delimiter = ',';
        var d = Get("delimiter");

        if (d is not null)
            delimiter = d == "tab" ? '\t' : d.Length == 1 ? d[0] : throw new ArgumentException("--delimiter: один символ или 'tab'.");

        return new FormatOptions
        {
            RecordPath = Get("record-path"),
            RootName = Get("root"),
            RecordName = Get("record"),
            Delimiter = delimiter,
            SanitizeFormulas = Sanitize
        };
    }
}
