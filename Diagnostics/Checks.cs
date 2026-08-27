using StringSortProof.Counting;

namespace StringSortProof.Diagnostics;

/// <summary>
/// Сверка: каждая запись обязана вернуть набор, отсортированный по правилу
/// своего компаратора, а записи с одним и тем же компаратором - одинаковый
/// ответ. Останавливает прогон при расхождении, иначе замер сравнивал бы
/// записи, которые делают разную работу.
/// </summary>
public static class Checks
{
    private static readonly int[] Counts = [1_000, 10_000];

    public static bool Print()
    {
        Console.WriteLine($"Runtime: {Environment.Version}");
        Console.WriteLine();
        Console.WriteLine($"{"Проверка",-46}{"Строк",8}{"Итог",10}");

        bool passed = true;
        foreach (int count in Counts)
        {
            foreach (string data in Datasets.Names)
            {
                string[] source = Datasets.Create(data, count);
                foreach ((string name, IComparer<string> comparer) in Comparers.All)
                {
                    passed &= Row($"{data}: Array.Sort с {name} отсортировал", count, Subjects.IsSorted(Subjects.ArrayWith(source, comparer), comparer));
                }

                string[] byOrdinal = Subjects.ArrayWith(source, Comparers.Ordinal);

                passed &= Row($"{data}: List.Sort с Ordinal даёт то же", count, Subjects.ListWith(source, Comparers.Ordinal).SequenceEqual(byOrdinal, StringComparer.Ordinal));
                passed &= Row($"{data}: Span.Sort с Ordinal даёт то же", count, Subjects.SpanWith(source, Comparers.Ordinal).SequenceEqual(byOrdinal, StringComparer.Ordinal));
                
                passed &= Row($"{data}: OrderBy с Ordinal даёт то же", count, Subjects.OrderByWith(source, Comparers.Ordinal).SequenceEqual(byOrdinal, StringComparer.Ordinal));
                passed &= Row($"{data}: Comparison даёт то же, что Ordinal", count, Subjects.ArrayComparison(source, Comparers.OrdinalComparison).SequenceEqual(byOrdinal, StringComparer.Ordinal));

                string[] byDefault = Subjects.ArrayDefault(source);

                passed &= Row($"{data}: List.Sort без компаратора даёт то же", count, Subjects.ListDefault(source).SequenceEqual(byDefault, StringComparer.Ordinal));
                passed &= Row($"{data}: OrderBy без компаратора даёт то же", count, Subjects.OrderByDefault(source).SequenceEqual(byDefault, StringComparer.Ordinal));
            }
        }

        Console.WriteLine();
        Console.WriteLine(passed ? "Сверка прошла." : "Сверка не прошла.");

        return passed;
    }

    private static bool Row(string what, int count, bool ok)
    {
        Console.WriteLine($"{what,-46}{count,8}{(ok ? "да" : "НЕТ"),10}");
        return ok;
    }
}
