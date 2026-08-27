namespace StringSortProof.Counting;

/// <summary>
/// Все способы задать порядок строк, попавшие в замер.
/// Default - это то, что берёт Array.Sort, когда компаратор не передан:
/// Comparer&lt;string&gt;.Default идёт в string.CompareTo, а тот сравнивает
/// по правилам языка, настроенного на машине.
/// </summary>
public static class Comparers
{
    public static readonly IComparer<string> Default = Comparer<string>.Default;

    public static readonly IComparer<string> CurrentCulture = StringComparer.CurrentCulture;
    public static readonly IComparer<string> InvariantCulture = StringComparer.InvariantCulture;

    public static readonly IComparer<string> Ordinal = StringComparer.Ordinal;
    public static readonly IComparer<string> OrdinalIgnoreCase = StringComparer.OrdinalIgnoreCase;

    /// <summary>
    /// Сравнение по кодам символов делегатом, а не объектом. Пара
    /// к Ordinal: показывает, влияет ли на время то, чем задан порядок.
    /// </summary>
    public static readonly Comparison<string> OrdinalComparison = string.CompareOrdinal;

    public static readonly (string Name, IComparer<string> Comparer)[] All =
    [
        ("Default", Default),
        ("CurrentCulture", CurrentCulture),
        ("InvariantCulture", InvariantCulture),
        ("Ordinal", Ordinal),
        ("OrdinalIgnoreCase", OrdinalIgnoreCase),
    ];
}
