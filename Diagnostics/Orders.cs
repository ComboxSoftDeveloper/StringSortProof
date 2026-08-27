using System.Globalization;

using StringSortProof.Counting;

namespace StringSortProof.Diagnostics;

/// <summary>
/// Один и тот же набор, отсортированный по правилам разных языков.
/// Отвечает на сомнение "порядок везде одинаковый, разница только
/// во времени": строки печатаются целиком, и расхождение видно глазами.
/// Набор небольшой и подобран так, чтобы правила языков на нём
/// расходились: буквы с надстрочными знаками, регистр, подчёркивание,
/// цифры.
/// Экранированная запись букв нужна, чтобы файл читался одинаково
/// независимо от кодировки, в которой его откроют.
/// </summary>
public static class Orders
{
    private static readonly string[] Sample =
    [
        "Apple", "apple", "Banana", "banana", "z", "Z", "_x", "1a", "abc", "ABC",
        "\u00e4pfel", "affe", "\u00f6l", "ol", "\u00e5r", "ar", "caf\u00e9", "cafe",
    ];

    private static readonly string[] Cultures = ["en-US", "sv-SE", "de-DE", "tr-TR", "ru-RU"];

    public static void Print()
    {
        Console.WriteLine($"Runtime: {Environment.Version}");
        Console.WriteLine($"Культура процесса: {CultureInfo.CurrentCulture.Name}");
        Console.WriteLine();
        Console.WriteLine($"Исходный набор: {string.Join(" ", Sample)}");
        Console.WriteLine();

        string[] ordinal = Subjects.ArrayWith(Sample, Comparers.Ordinal);

        Console.WriteLine($"  {"Порядок",-28}{"Строки"}");
        Console.WriteLine($"  {"Ordinal",-28}{string.Join(" ", ordinal)}");
        Console.WriteLine($"  {"OrdinalIgnoreCase",-28}{string.Join(" ", Subjects.ArrayWith(Sample, Comparers.OrdinalIgnoreCase))}");
        Console.WriteLine($"  {"InvariantCulture",-28}{string.Join(" ", Subjects.ArrayWith(Sample, Comparers.InvariantCulture))}");
        Console.WriteLine();

        CultureInfo saved = CultureInfo.CurrentCulture;

        try
        {
            foreach (string culture in Cultures)
            {
                CultureInfo.CurrentCulture = new CultureInfo(culture);

                string[] result = Subjects.ArrayDefault(Sample);
                bool sameAsOrdinal = result.SequenceEqual(ordinal, StringComparer.Ordinal);

                Console.WriteLine($"  {"без компаратора, " + culture,-28}{string.Join(" ", result)}");
                Console.WriteLine($"  {"  порядок как у Ordinal",-28}{(sameAsOrdinal ? "да" : "нет")}");
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = saved;
        }

        Console.WriteLine();
        Console.WriteLine("Сортировка без компаратора идёт через Comparer<string>.Default, а он");
        Console.WriteLine("сравнивает по правилам языка, настроенного на машине.");
    }
}
