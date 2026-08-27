namespace StringSortProof.Counting;

/// <summary>
/// Счётчик обращений к компаратору. Нужен, чтобы разделить два вопроса:
/// сколько сравнений делает сортировка и сколько занимает одно сравнение.
/// Все варианты получают компаратор объектом и обращаются к нему через
/// IComparer&lt;string&gt;, поэтому путь до сравнения у них одинаковый
/// и числа сравнимы между собой.
/// Счётчик работает только в отчётах. В замерах времени он не участвует,
/// иначе мерялся бы он сам.
/// </summary>
public static class CallCounter
{
    public static long Comparisons { get; private set; }

    public static void Reset() => Comparisons = 0;

    public static void Count() => Comparisons++;
}
