namespace DataConverter.Exceptions;
 
public abstract class ConversionException : Exception
{
    protected ConversionException(string message, Exception? inner = null) : base(message, inner) { }
}
 
public class ReadException : ConversionException
{
    public ReadException(string message, Exception? inner = null) : base(message, inner) { }
}
 
public sealed class InvalidSourceFormatException : ReadException
{
    public string Format { get; }
    public int? Line { get; }
 
    public InvalidSourceFormatException(string format, string detail, int? line = null, Exception? inner = null)
        : base(line is null ? $"Некорректный {format}: {detail}" : $"Некорректный {format} (строка {line}): {detail}", inner)
    {
        Format = format;
        Line = line;
    }
}
 
public sealed class RecordPathNotFoundException : ReadException
{
    public string RecordPath { get; }
 
    public RecordPathNotFoundException(string recordPath)
        : base($"Путь к записям '{recordPath}' не найден во входном файле.")
    {
        RecordPath = recordPath;
    }
}
 
public class WriteException : ConversionException
{
    public WriteException(string message, Exception? inner = null) : base(message, inner) { }
}