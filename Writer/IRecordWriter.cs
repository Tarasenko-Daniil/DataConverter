using DataConverter.Models;

namespace DataConverter.Writer;

public interface IRecordWriter
{
    int Write(IEnumerable<DataRecord> records, Stream output);
}
