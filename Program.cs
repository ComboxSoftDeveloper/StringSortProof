using System.Text;

using BenchmarkDotNet.Running;

using StringSortProof;
using StringSortProof.Benchmarks;
using StringSortProof.Diagnostics;

Console.OutputEncoding = Encoding.UTF8;

if (args.Contains("calls"))
{
    Calls.Print();
    return 0;
}

if (args.Contains("orders"))
{
    Orders.Print();
    return 0;
}

if (args.Contains("checks"))
{
    return Checks.Print() ? 0 : 1;
}

if (args.Contains("timing"))
{
    Timing.Print();
    return 0;
}

Type[] benchmarks =
[
    typeof(ComparerBench),
    typeof(DatasetBench),
    typeof(ContainerBench),
];

BenchmarkConfig config = new();

BenchmarkSwitcher switcher = BenchmarkSwitcher.FromTypes(benchmarks);
if (args.Length > 0)
{
    switcher.Run(args, config);
    return 0;
}

switcher.RunAll(config);
return 0;

// Все замеры, сразу четыре рантайма: dotnet run -c Release -f net10.0
// Сравнений на запись:  dotnet run -c Release -f net10.0 -- calls
// Порядок по языкам:   dotnet run -c Release -f net10.0 -- orders
// Сверка ответов:       dotnet run -c Release -f net10.0 -- checks
// Замер без BDN:        dotnet run -c Release -f net10.0 -- timing
// Весь прогон:          all.bat
