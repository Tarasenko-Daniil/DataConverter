namespace DataConverter.Core;

using System.Text;
using DataConverter.Formats;
using DataConverter.Models;
using DataConverter.Reader;
using DataConverter.Writer;

public static class ConverterFactory
{
    public static readonly string[] Formats = { "json", "xml", "csv" };

    public static string Detect(string path)
    {
        string ext = Path.GetExtension(path).ToLowerInvariant();

        if (ext == ".json")
            return "json";

        if (ext == ".xml")
            return "xml";

        if (ext == ".csv")
            return "csv";

        throw new ArgumentException("Неизвестный формат файла: " + ext);
    }

    public static IRecordReader CreateReader(string format, FormatOptions options)
    {
        format = format.ToLowerInvariant();

        if (format == "json")
            return new JsonRecordReader(options);

        if (format == "xml")
            return new XmlRecordReader(options);

        if (format == "csv")
            return new CsvRecordReader(options);

        throw new ArgumentException("Неизвестный формат: " + format);
    }

    public static IRecordWriter CreateWriter(string format, FormatOptions options)
    {
        format = format.ToLowerInvariant();

        if (format == "json")
            return new JsonRecordWriter(options);

        if (format == "xml")
            return new XmlRecordWriter(options);

        if (format == "csv")
            return new CsvRecordWriter(options);

        throw new ArgumentException("Неизвестный формат: " + format);
    }

    public static IReadOnlyList<DataRecord> ReadString(string format, string text, FormatOptions? options = null)
    {
        List<DataRecord> result = new List<DataRecord>();

        using var reader = new StringReader(text);

        foreach (DataRecord record in CreateReader(format, options ?? new FormatOptions()).Read(reader))
        {
            result.Add(record);
        }

        return result;
    }

    public static string WriteString(string format, IEnumerable<DataRecord> records, FormatOptions? options = null)
    {
        using MemoryStream buffer = new MemoryStream();
        CreateWriter(format, options?? new FormatOptions()).Write(records, buffer);
        return Encoding.UTF8.GetString(buffer.ToArray());
    }
}
