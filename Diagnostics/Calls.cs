using StringSortProof.Counting;

namespace StringSortProof.Diagnostics;

/// <summary>
/// Сколько сравнений делает сортировка с каждым компаратором. Отвечает
/// на главное сомнение: не в алгоритме ли дело. Если число сравнений
/// у всех вариантов одинаковое, сортировка делает одну и ту же работу,
/// а разница во времени приходится на само сравнение.
/// Рядом печатается, совпал ли порядок с порядком по кодам символов:
/// у части компараторов результат другой, и это часть замера,
/// а не помеха ему.
/// </summary>
public static class Calls
{
    private const int Count = 10_000;

    public static void Print()
    {
        Console.WriteLine($"Runtime: {Environment.Version}");
        Console.WriteLine($"Культура: {System.Globalization.CultureInfo.CurrentCulture.Name}");
        Console.WriteLine($"Режим сравнения строк без ICU: {AppContext.TryGetSwitch("System.Globalization.Invariant", out bool invariant) && invariant}");
        Console.WriteLine();

        foreach (string data in Datasets.Names)
        {
            string[] source = Datasets.Create(data, Count);
            string[] ordinal = Subjects.ArrayWith(source, Comparers.Ordinal);

            Console.WriteLine($"Набор {data}, {Count} строк");
            Console.WriteLine($"  {"Компаратор",-20}{"Сравнений",11}{"Отсортирован",14}{"Порядок как у Ordinal",24}");

            foreach ((string name, IComparer<string> comparer) in Comparers.All)
            {
                CallCounter.Reset();

                string[] result = Subjects.ArrayWith(source, new CountingComparer(comparer));
                long comparisons = CallCounter.Comparisons;

                bool sorted = Subjects.IsSorted(result, comparer);
                bool sameOrder = result.SequenceEqual(ordinal, StringComparer.Ordinal);

                Console.WriteLine($"  {name,-20}{comparisons,11}{(sorted ? "да" : "НЕТ"),14}{(sameOrder ? "да" : "нет"),24}");
            }

            Console.WriteLine();
        }
    }
}
