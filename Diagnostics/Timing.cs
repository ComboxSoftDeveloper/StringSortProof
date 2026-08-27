using System.Diagnostics;
using System.Runtime;

using StringSortProof.Counting;

namespace StringSortProof.Diagnostics;

/// <summary>
/// Тот же замер на Stopwatch. Нужен, чтобы главные числа стояли на двух
/// независимых счётчиках, и чтобы снять их в режимах, которые задаются
/// переменными среды.
/// Каждая запись меряется тремя проходами, печатается лучший из них
/// и разброс между ними.
/// </summary>
public static class Timing
{
    private const int WarmupRuns = 5;
    private const int Passes = 3;

    private const int BudgetMilliseconds = 300;
    private const int MinimumRuns = 5;

    private static readonly int[] Counts = [1_000, 10_000, 100_000];

    public static void Print()
    {
        Console.WriteLine($"Runtime: {Environment.Version}");
        Console.WriteLine($"Культура: {System.Globalization.CultureInfo.CurrentCulture.Name}");
        Console.WriteLine($"Серверный сборщик: {GCSettings.IsServerGC}");
        Console.WriteLine($"Сравнение строк без ICU: {AppContext.TryGetSwitch("System.Globalization.Invariant", out bool invariant) && invariant}");
        Console.WriteLine();
        Console.WriteLine($"{"Запись",-30}{"1000",14}{"10000",14}{"100000",14}   микросекунд, лучший из 3");

        Row("Copy", (source, _) => Subjects.Copy(source));
        
        Row("Array.Sort без компаратора", (source, _) => Subjects.ArrayDefault(source));
        Row("Array.Sort CurrentCulture", (source, _) => Subjects.ArrayWith(source, Comparers.CurrentCulture));
        
        Row("Array.Sort InvariantCulture", (source, _) => Subjects.ArrayWith(source, Comparers.InvariantCulture));
        Row("Array.Sort Ordinal", (source, _) => Subjects.ArrayWith(source, Comparers.Ordinal));
        
        Row("Array.Sort OrdinalIgnoreCase", (source, _) => Subjects.ArrayWith(source, Comparers.OrdinalIgnoreCase));
        Row("Array.Sort Comparison", (source, _) => Subjects.ArrayComparison(source, Comparers.OrdinalComparison));
        
        Row("List.Sort без компаратора", (source, _) => Subjects.ListDefault(source));
        Row("List.Sort Ordinal", (source, _) => Subjects.ListWith(source, Comparers.Ordinal));
        
        Row("Span.Sort без компаратора", (source, _) => Subjects.SpanDefault(source));
        Row("Span.Sort Ordinal", (source, _) => Subjects.SpanWith(source, Comparers.Ordinal));
        
        Row("OrderBy без компаратора", (source, _) => Subjects.OrderByDefault(source));
        Row("OrderBy Ordinal", (source, _) => Subjects.OrderByWith(source, Comparers.Ordinal));

        Console.WriteLine();
        Console.WriteLine("В скобках - насколько худший проход отличается от лучшего.");
    }

    private static void Row(string what, Func<string[], int, string[]> action)
    {
        Console.Write($"{what,-30}");

        foreach (int count in Counts)
        {
            string[] source = Datasets.Create(Datasets.Words, count);
            Write(() => action(source, count));
        }

        Console.WriteLine();
    }

    private static void Write(Func<string[]> action)
    {
        double best = double.MaxValue;
        double worst = 0;

        for (int pass = 0; pass < Passes; pass++)
        {
            double result = Measure(action);

            best = Math.Min(best, result);
            worst = Math.Max(worst, result);
        }

        double spread = best == 0 ? 0 : (worst - best) / best * 100;

        Console.Write($"{$"{best:F1} ({spread:F0}%)",14}");
    }

    private static double Measure(Func<string[]> action)
    {
        long sink = 0;
        for (int i = 0; i < WarmupRuns; i++)
        {
            sink += action().Length;
        }

        Stopwatch stopwatch = Stopwatch.StartNew();

        long runs = 0;
        while (runs < MinimumRuns || stopwatch.ElapsedMilliseconds < BudgetMilliseconds)
        {
            sink += action().Length;
            runs++;
        }

        stopwatch.Stop();

        return sink == long.MinValue ? 0 : stopwatch.Elapsed.TotalMilliseconds * 1_000 / runs;
    }
}
