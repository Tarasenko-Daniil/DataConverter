namespace DataConverter.Cli;

using DataConverter.Core;
using DataConverter.Exceptions;
using DataConverter.Scenarios;

public static class CliApp
{
    public static int Run(string[] args)
    {
        try
        {
            switch (args[0])
            {
                case "convert": return Convert(Args.Parse(args[1..]));
                case "roundtrip": return RoundTripCommand(Args.Parse(args[1..]));
                case "-h":
                case "--help":
                    Help.Print();
                    return 0;
                default:
                    return Fail($"Неизвестная команда '{args[0]}'.");
            }
        }
        catch (ConversionException ex)
        {
            Console.Error.WriteLine("Ошибка конвертации: " + ex.Message);
            return 2;
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine("Ошибка: " + ex.Message);
            return 2;
        }
    }

    private static int Convert(Args a)
    {
        if (a.Positional.Count != 2)
            return Fail("convert: нужно указать <вход> и <выход>.");

        var input = a.Positional[0];
        var output = a.Positional[1];
        var from = a.Get("from") ?? ConverterFactory.Detect(input);
        var to = a.Get("to") ?? ConverterFactory.Detect(output);
        var count = ConversionService.ConvertFile(input, output, from, to, a.ToOptions());

        Console.WriteLine($"{from} -> {to}: записей {count}, результат: {output}");
        return 0;
    }

    private static int RoundTripCommand(Args a)
    {
        var via = a.Get("via");
        if (a.Positional.Count != 1 || via is null)
            return Fail("roundtrip: нужно <файл> --via <json|xml|csv>.");

        var path = a.Positional[0];
        var from = a.Get("from") ?? ConverterFactory.Detect(path);
        var result = ConversionService.RoundTrip(path, from, via, a.ToOptions());
        RoundTripScenario.PrintReport(from, via, result, showText: a.Flags.ContainsKey("show"));
        return 0;
    }

    private static int Fail(string message)
    {
        Console.Error.WriteLine(message);
        Help.Print();
        return 1;
    }
}
