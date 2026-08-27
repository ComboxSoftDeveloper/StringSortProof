using BenchmarkDotNet.Attributes;

using StringSortProof.Counting;

namespace StringSortProof.Benchmarks;

/// <summary>
/// Тот же вопрос у разных способов отсортировать. Отвечает на сомнение
/// "это особенность Array.Sort": у List, Span и OrderBy та же пара.
/// </summary>
[MemoryDiagnoser]
public class ContainerBench
{
    [Params(10_000)]
    public int Count { get; set; }

    private string[] _source = null!;

    [GlobalSetup]
    public void Setup() => _source = Datasets.Create(Datasets.Words, Count);

    [Benchmark(Baseline = true)]
    public string[] Array_Default() => Subjects.ArrayDefault(_source);

    [Benchmark]
    public string[] Array_Ordinal() => Subjects.ArrayWith(_source, Comparers.Ordinal);

    [Benchmark]
    public string[] List_Default() => Subjects.ListDefault(_source);

    [Benchmark]
    public string[] List_Ordinal() => Subjects.ListWith(_source, Comparers.Ordinal);

    [Benchmark]
    public string[] Span_Default() => Subjects.SpanDefault(_source);

    [Benchmark]
    public string[] Span_Ordinal() => Subjects.SpanWith(_source, Comparers.Ordinal);

    [Benchmark]
    public string[] OrderBy_Default() => Subjects.OrderByDefault(_source);

    [Benchmark]
    public string[] OrderBy_Ordinal() => Subjects.OrderByWith(_source, Comparers.Ordinal);
}
