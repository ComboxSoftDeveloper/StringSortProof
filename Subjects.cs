using System.Runtime.CompilerServices;

using StringSortProof.Counting;

namespace StringSortProof;

/// <summary>
/// Все измеряемые записи. Каждая сортирует копию одного и того же набора:
/// без копии второй вызов сортировал бы уже отсортированное.
/// Сколько занимает копирование само по себе, показывает Copy.
/// </summary>
public static class Subjects
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] Copy(string[] source) => (string[])source.Clone();

    // Массив. Различается только то, чем задан порядок.

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] ArrayDefault(string[] source)
    {
        string[] work = (string[])source.Clone();

        Array.Sort(work);
        return work;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] ArrayWith(string[] source, IComparer<string> comparer)
    {
        string[] work = (string[])source.Clone();

        Array.Sort(work, comparer);
        return work;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] ArrayComparison(string[] source, Comparison<string> comparison)
    {
        string[] work = (string[])source.Clone();

        Array.Sort(work, comparison);
        return work;
    }

    // Другие способы отсортировать тот же набор.

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] ListDefault(string[] source)
    {
        List<string> work = [.. source];

        work.Sort();
        return [.. work];
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] ListWith(string[] source, IComparer<string> comparer)
    {
        List<string> work = [.. source];

        work.Sort(comparer);
        return [.. work];
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] SpanDefault(string[] source)
    {
        string[] work = (string[])source.Clone();

        work.AsSpan().Sort();
        return work;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] SpanWith(string[] source, IComparer<string> comparer)
    {
        string[] work = (string[])source.Clone();

        work.AsSpan().Sort(comparer);
        return work;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] OrderByDefault(string[] source) => [.. source.OrderBy(static x => x)];

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] OrderByWith(string[] source, IComparer<string> comparer) => [.. source.OrderBy(static x => x, comparer)];

    /// <summary>
    /// Проверка, что набор отсортирован по правилу того компаратора,
    /// которым его сортировали.
    /// </summary>
    public static bool IsSorted(string[] items, IComparer<string> comparer)
    {
        for (int i = 1; i < items.Length; i++)
        {
            if (comparer.Compare(items[i - 1], items[i]) > 0)
            {
                return false;
            }
        }

        return true;
    }
}
