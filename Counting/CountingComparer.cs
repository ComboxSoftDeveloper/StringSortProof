namespace StringSortProof.Counting;

/// <summary>
/// Обёртка над любым компаратором строк, которая считает свои вызовы.
/// Порядок задаёт тот же, что и обёрнутый компаратор.
/// </summary>
public sealed class CountingComparer(IComparer<string> inner) : IComparer<string>
{
    public int Compare(string? x, string? y)
    {
        CallCounter.Count();
        return inner.Compare(x, y);
    }
}
