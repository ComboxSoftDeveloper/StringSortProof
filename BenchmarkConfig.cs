using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Toolchains.CsProj;
using BenchmarkDotNet.Toolchains.DotNetCli;

namespace StringSortProof;

/// <summary>
/// Четыре рантайма одним прогоном. BenchmarkDotNet 0.15.8 не знает
/// про net11.0: запуск под ним падает на проверке с NotImplementedException,
/// а RuntimeMoniker для него не заведён. Поэтому цель задаётся не обозначением,
/// а строкой, и рантайм выбирается набором заданий, а не ключом -f.
/// Прогон запускается под net10.0, задания собирают проект под свою цель.
/// Опорное задание - net10.0: столбец Ratio показывает, во сколько раз
/// остальные рантаймы отличаются от него на том же методе.
/// Конфигурация начинается с DefaultConfig: без него у прогона нет ни
/// вывода в консоль, ни колонок со статистикой, и отчёты выходят пустыми.
/// </summary>
public sealed class BenchmarkConfig : ManualConfig
{
    public BenchmarkConfig()
    {
        Add(DefaultConfig.Instance);

        AddJob(Runtime("net8.0", "net80", ".NET 8.0"));
        AddJob(Runtime("net9.0", "net90", ".NET 9.0"));

        AddJob(Runtime("net10.0", "net100", ".NET 10.0").AsBaseline());
        AddJob(Runtime("net11.0", "net110", ".NET 11.0"));

        AddExporter(MarkdownExporter.GitHub);

        AddExporter(HtmlExporter.Default);
        AddExporter(CsvExporter.Default);
    }

    /// <summary>
    /// Имя задания печатается в отчёте, а его номер попадает в имена
    /// файлов, поэтому в номере нет ни точек, ни пробелов.
    /// </summary>
    private static Job Runtime(string moniker, string id, string name)
    {
        NetCoreAppSettings settings = new(targetFrameworkMoniker: moniker, runtimeFrameworkVersion: null, name: name);

        return Job.Default
            .WithToolchain(CsProjCoreToolchain.From(settings))
            .WithId(id);
    }
}
