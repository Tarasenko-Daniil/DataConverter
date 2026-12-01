using DataConverter.Models;

namespace DataConverter;

public interface IRecordReader
{
    IEnumerable<DataRecord> Read(TextReader input);
}

public interface IRecordWriter
{
    int Write(IEnumerable<DataRecord> records, Stream output);
}
