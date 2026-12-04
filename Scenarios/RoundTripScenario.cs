namespace DataConverter.Scenarios;

using DataConverter.Core;
using DataConverter.Formats;

public static class RoundTripScenario
{
    public static RoundTripResult Run(string path, string from, string via) =>
        ConversionService.RoundTrip(path, from, via, new FormatOptions());

    public static void PrintReport(string from, string via, RoundTripResult result, bool showText)
    {
        Console.WriteLine($"==== {from} -> {via} -> {from} ====");

        if (showText)
        {
            Console.WriteLine($"--- промежуточный {via}:\n{result.ViaText}");
            Console.WriteLine($"--- обратно в {from}:\n{result.BackText}");
        }

        var before = RecordDump.Lines(result.Original, typed: true);
        var after = RecordDump.Lines(result.Back, typed: true);

        if (before.SequenceEqual(after))
        {
            Console.WriteLine("OK: без потерь.\n");
            return;
        }

        if (RecordDump.Lines(result.Original, typed: false).SequenceEqual(RecordDump.Lines(result.Back, typed: false)))
        {
            Console.WriteLine("Структура сохранилась, потеряны только типы (числа/bool стали строками):");
        }
        else
        {
            Console.WriteLine("ДАННЫЕ ИЗМЕНИЛИСЬ:");
        }

        foreach (var line in RecordDump.Diff(before, after))
            Console.WriteLine("  " + line);
        Console.WriteLine();
    }
}
