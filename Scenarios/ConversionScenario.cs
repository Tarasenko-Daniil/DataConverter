namespace DataConverter.Scenarios;

using System.Diagnostics;
using DataConverter.Core;
using DataConverter.Formats;

public sealed record ConversionResult(int Count, TimeSpan Elapsed, string OutputPath);

public static class ConversionScenario
{
    public static string DefaultOutput(string input, string to) =>
        Path.Combine("output", Path.GetFileNameWithoutExtension(input) + "." + to);

    public static ConversionResult Run(string input, string output, string from, string to)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(output));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var watch = Stopwatch.StartNew();
        var count = ConversionService.ConvertFile(input, output, from, to, new FormatOptions());
        watch.Stop();

        return new ConversionResult(count, watch.Elapsed, Path.GetFullPath(output));
    }
}
