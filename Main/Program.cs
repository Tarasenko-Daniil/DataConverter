namespace DataConverter.Main;

using System.Text;
using DataConverter.Core;
using DataConverter.Exceptions;
using DataConverter.Formats;
using DataConverter.UI;
static class Program
{
    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        if (args.Length == 0)
            return new Consoleui().Run();

        try
        {
            switch (args[0])
            {
                case "convert": return Convert(Args.Parse(args[1..]));
                case "roundtrip": return RoundTripCommand(Args.Parse(args[1..]));
                case "-h":
                case "--help":
                    Usage();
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
        Consoleui.PrintRoundTrip(from, via, result, showText: a.Flags.ContainsKey("show"));
        return 0;
    }

    private static int Fail(string message)
    {
        Console.Error.WriteLine(message);
        Usage();
        return 1;
    }

    private static void Usage()
    {
        Console.WriteLine("""
            Использование:
              convert   <вход> <выход> [--from json|xml|csv] [--to json|xml|csv] [опции]
              roundtrip <файл> --via json|xml|csv [--show] [опции]   (A -> B -> A и сравнение)
              (без аргументов)                                        интерактивное меню

            Опции:
              --record-path a.b   путь к записям (JSON, XML)
              --root name         корневой элемент/ключ при записи (JSON, XML)
              --record name       имя элемента записи (XML)
              --delimiter ;       разделитель CSV (или 'tab')
              --sanitize          защита CSV от формул
            """);
    }

    private class Args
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
}
