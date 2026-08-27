using BenchmarkDotNet.Attributes;

using StringSortProof.Counting;

namespace StringSortProof.Benchmarks;

/// <summary>
/// Тот же вопрос на разных наборах строк. Отвечает на сомнение
/// "дело не в правилах языка, а в том, какие строки взяты": набор
/// меняется, а разница между Default и Ordinal остаётся.
/// </summary>
[MemoryDiagnoser]
public class DatasetBench
{
    [Params(Datasets.Digits, Datasets.Words, Datasets.Prefix, Datasets.Diacritics, Datasets.Long)]
    public string Data { get; set; } = Datasets.Words;

    private string[] _source = null!;

    [GlobalSetup]
    public void Setup() => _source = Datasets.Create(Data, 10_000);

    [Benchmark(Baseline = true)]
    public string[] Default() => Subjects.ArrayDefault(_source);

    [Benchmark]
    public string[] Ordinal() => Subjects.ArrayWith(_source, Comparers.Ordinal);
}
