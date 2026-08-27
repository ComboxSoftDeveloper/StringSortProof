using BenchmarkDotNet.Attributes;

using StringSortProof.Counting;

namespace StringSortProof.Benchmarks;

/// <summary>
/// Чем задан порядок. Набор, размер и способ сортировки одинаковые,
/// различается только компаратор.
/// Copy не сортирует и показывает, сколько занимает копия, которая есть
/// в каждой записи.
/// </summary>
[MemoryDiagnoser]
public class ComparerBench
{
    [Params(1_000, 10_000, 100_000)]
    public int Count { get; set; }

    private string[] _source = null!;

    [GlobalSetup]
    public void Setup()
    {
        _source = Datasets.Create(Datasets.Words, Count);

        foreach ((string name, IComparer<string> comparer) in Comparers.All)
        {
            if (!Subjects.IsSorted(Subjects.ArrayWith(_source, comparer), comparer))
            {
                throw new InvalidOperationException($"{name}: сверка Setup не сошлась");
            }
        }
    }

    [Benchmark]
    public string[] Copy() => Subjects.Copy(_source);

    [Benchmark(Baseline = true)]
    public string[] Default() => Subjects.ArrayDefault(_source);

    [Benchmark]
    public string[] CurrentCulture() => Subjects.ArrayWith(_source, Comparers.CurrentCulture);

    [Benchmark]
    public string[] InvariantCulture() => Subjects.ArrayWith(_source, Comparers.InvariantCulture);

    [Benchmark]
    public string[] Ordinal() => Subjects.ArrayWith(_source, Comparers.Ordinal);

    [Benchmark]
    public string[] OrdinalIgnoreCase() => Subjects.ArrayWith(_source, Comparers.OrdinalIgnoreCase);

    [Benchmark]
    public string[] OrdinalComparison() => Subjects.ArrayComparison(_source, Comparers.OrdinalComparison);
}
