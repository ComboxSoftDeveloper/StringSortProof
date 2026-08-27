namespace StringSortProof.Counting;

/// <summary>
/// Наборы строк. Разные наборы закрывают разные сомнения: дело может быть
/// в длине строк, в одинаковом начале, в том, что буквы только английские,
/// или в том, что строки на самом деле числа.
/// Все наборы строятся с постоянным начальным значением, поэтому в каждом
/// прогоне и на каждой машине они одинаковые.
/// </summary>
public static class Datasets
{
    public const string Digits = "digits";
    
    public const string Words = "words";
    public const string Prefix = "prefix";
    
    public const string Diacritics = "diacritics";
    public const string Long = "long";

    public static readonly string[] Names = [Digits, Words, Prefix, Diacritics, Long];
    private const string Latin = "abcdefghijklmnopqrstuvwxyz";

    // Буквы записаны экранированно, чтобы файл читался одинаково независимо
    // от кодировки, в которой его откроют.
    private const string Accented = "abcde\u00e4\u00f6\u00e5\u00e9\u00e8\u00fc\u00f1\u010d\u0161\u017e";

    public static string[] Create(string name, int count)
    {
        Random random = new(42);

        return name switch
        {
            Digits => Build(count, () => random.Next().ToString()),
            Words => Build(count, () => Word(random, Latin, random.Next(4, 12))),
            Prefix => Build(count, () => "Order-2026-08-" + Word(random, Latin, 6)),
            Diacritics => Build(count, () => Word(random, Accented, random.Next(4, 12))),
            Long => Build(count, () => Word(random, Latin, 128)),
            _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Неизвестный набор"),
        };
    }

    private static string[] Build(int count, Func<string> next)
    {
        // Строки берутся неповторяющимися: при равных строках порядок зависел
        // бы от устойчивости сортировки, а она у Array.Sort не гарантируется,
        // и сравнивать порядки между собой было бы нечем.
        HashSet<string> unique = new(StringComparer.Ordinal);

        while (unique.Count < count)
        {
            unique.Add(next());
        }

        return [.. unique];
    }

    private static string Word(Random random, string alphabet, int length)
    {
        char[] letters = new char[length];
        for (int i = 0; i < length; i++)
        {
            letters[i] = alphabet[random.Next(alphabet.Length)];
        }

        return new string(letters);
    }
}
