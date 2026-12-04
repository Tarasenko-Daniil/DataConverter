namespace DataConverter.Core;

using System.Text;
using DataConverter.Formats;
using DataConverter.Models;

public static class ConversionService
{
    public static int ConvertFile(string input, string output, string from, string to, FormatOptions options)
    {
        var reader = ConverterFactory.CreateReader(from, options);
        var writer = ConverterFactory.CreateWriter(to, options);

        var outputPath = Path.GetFullPath(output);
        var temporaryPath = Path.Combine(Path.GetDirectoryName(outputPath)!, $".{Guid.NewGuid():N}.tmp");

        using var source = new StreamReader(input, Encoding.UTF8);
        var destination = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        try
        {
            int count;
            using (destination)
                count = writer.Write(reader.Read(source), destination);

            source.Close();
            File.Move(temporaryPath, outputPath, overwrite: true);
            return count;
        }
        catch
        {
            try { File.Delete(temporaryPath); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            throw;
        }
    }

    public static IReadOnlyList<DataRecord> ReadFile(string path, string format, FormatOptions options)
    {
        using var source = new StreamReader(path, Encoding.UTF8);
        return ConverterFactory.CreateReader(format, options).Read(source).ToList();
    }

    public static RoundTripResult RoundTrip(string path, string from, string via, FormatOptions options)
    {
        var original = ReadFile(path, from, options);
        var intermediateOptions = new FormatOptions { Delimiter = options.Delimiter };
        var viaText = ConverterFactory.WriteString(via, original, intermediateOptions);
        var viaRecords = ConverterFactory.ReadString(via, viaText, intermediateOptions);
        var backText = ConverterFactory.WriteString(from, viaRecords, intermediateOptions);
        var back = ConverterFactory.ReadString(from, backText, intermediateOptions);

        return new RoundTripResult(original, back, viaText, backText);
    }
}

public sealed record RoundTripResult(
    IReadOnlyList<DataRecord> Original,
    IReadOnlyList<DataRecord> Back,
    string ViaText,
    string BackText);
