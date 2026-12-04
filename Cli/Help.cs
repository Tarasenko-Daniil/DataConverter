namespace DataConverter.Cli;

public static class Help
{
    public static void Print()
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
}
