```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.20348.5386)
Intel Xeon Silver 4314 CPU 2.40GHz, 2 CPU, 64 logical and 32 physical cores
.NET SDK 11.0.100-preview.5.26302.115
  [Host] : .NET 10.0.1 (10.0.1, 10.0.125.57005), X64 RyuJIT x86-64-v4
  net100 : .NET 10.0.1 (10.0.1, 10.0.125.57005), X64 RyuJIT x86-64-v4
  net110 : .NET 11.0.0 (11.0.0-preview.5.26302.115, 11.0.26.30315), X64 RyuJIT x86-64-v4
  net80  : .NET 8.0.16 (8.0.16, 8.0.1625.21506), X64 RyuJIT x86-64-v4
  net90  : .NET 9.0.5 (9.0.5, 9.0.525.21509), X64 RyuJIT x86-64-v4


```
| Method  | Job    | Toolchain | Data       | Mean     | Error     | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|-------- |------- |---------- |----------- |---------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| **Default** | **net100** | **.NET 10.0** | **diacritics** | **8.052 ms** | **0.0575 ms** | **0.0480 ms** |  **1.00** |    **0.01** |      **-** |  **78.15 KB** |        **1.00** |
| Ordinal | net100 | .NET 10.0 | diacritics | 2.320 ms | 0.0176 ms | 0.0165 ms |  0.29 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
| Default | net110 | .NET 11.0 | diacritics | 7.968 ms | 0.0601 ms | 0.0533 ms |  0.99 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net110 | .NET 11.0 | diacritics | 2.239 ms | 0.0195 ms | 0.0182 ms |  0.28 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
| Default | net80  | .NET 8.0  | diacritics | 8.530 ms | 0.1075 ms | 0.1006 ms |  1.06 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net80  | .NET 8.0  | diacritics | 1.901 ms | 0.0155 ms | 0.0145 ms |  0.24 |    0.00 | 5.8594 |  78.21 KB |        1.00 |
| Default | net90  | .NET 9.0  | diacritics | 8.056 ms | 0.0629 ms | 0.0491 ms |  1.00 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net90  | .NET 9.0  | diacritics | 1.994 ms | 0.0062 ms | 0.0052 ms |  0.25 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
|         |        |           |            |          |           |           |       |         |        |           |             |
| **Default** | **net100** | **.NET 10.0** | **digits**     | **7.605 ms** | **0.0706 ms** | **0.0660 ms** |  **1.00** |    **0.01** |      **-** |  **78.15 KB** |        **1.00** |
| Ordinal | net100 | .NET 10.0 | digits     | 2.105 ms | 0.0193 ms | 0.0161 ms |  0.28 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
| Default | net110 | .NET 11.0 | digits     | 7.222 ms | 0.0490 ms | 0.0458 ms |  0.95 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net110 | .NET 11.0 | digits     | 2.032 ms | 0.0086 ms | 0.0080 ms |  0.27 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
| Default | net80  | .NET 8.0  | digits     | 8.189 ms | 0.0689 ms | 0.0611 ms |  1.08 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net80  | .NET 8.0  | digits     | 2.040 ms | 0.0126 ms | 0.0118 ms |  0.27 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
| Default | net90  | .NET 9.0  | digits     | 7.783 ms | 0.0947 ms | 0.0791 ms |  1.02 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net90  | .NET 9.0  | digits     | 2.064 ms | 0.0112 ms | 0.0105 ms |  0.27 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
|         |        |           |            |          |           |           |       |         |        |           |             |
| **Default** | **net100** | **.NET 10.0** | **long**       | **6.508 ms** | **0.0382 ms** | **0.0319 ms** |  **1.00** |    **0.01** |      **-** |  **78.15 KB** |        **1.00** |
| Ordinal | net100 | .NET 10.0 | long       | 1.805 ms | 0.0140 ms | 0.0131 ms |  0.28 |    0.00 | 5.8594 |  78.21 KB |        1.00 |
| Default | net110 | .NET 11.0 | long       | 6.259 ms | 0.0380 ms | 0.0337 ms |  0.96 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net110 | .NET 11.0 | long       | 1.725 ms | 0.0210 ms | 0.0196 ms |  0.27 |    0.00 | 5.8594 |  78.21 KB |        1.00 |
| Default | net80  | .NET 8.0  | long       | 7.286 ms | 0.0599 ms | 0.0531 ms |  1.12 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net80  | .NET 8.0  | long       | 1.814 ms | 0.0113 ms | 0.0100 ms |  0.28 |    0.00 | 5.8594 |  78.21 KB |        1.00 |
| Default | net90  | .NET 9.0  | long       | 6.876 ms | 0.0613 ms | 0.0574 ms |  1.06 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net90  | .NET 9.0  | long       | 1.935 ms | 0.0149 ms | 0.0140 ms |  0.30 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
|         |        |           |            |          |           |           |       |         |        |           |             |
| **Default** | **net100** | **.NET 10.0** | **prefix**     | **8.201 ms** | **0.0713 ms** | **0.0595 ms** |  **1.00** |    **0.01** |      **-** |  **78.15 KB** |        **1.00** |
| Ordinal | net100 | .NET 10.0 | prefix     | 2.113 ms | 0.0108 ms | 0.0090 ms |  0.26 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
| Default | net110 | .NET 11.0 | prefix     | 7.964 ms | 0.0736 ms | 0.0653 ms |  0.97 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net110 | .NET 11.0 | prefix     | 2.356 ms | 0.0090 ms | 0.0084 ms |  0.29 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
| Default | net80  | .NET 8.0  | prefix     | 8.656 ms | 0.0772 ms | 0.0684 ms |  1.06 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net80  | .NET 8.0  | prefix     | 2.238 ms | 0.0123 ms | 0.0115 ms |  0.27 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
| Default | net90  | .NET 9.0  | prefix     | 8.433 ms | 0.1582 ms | 0.1479 ms |  1.03 |    0.02 |      - |  78.15 KB |        1.00 |
| Ordinal | net90  | .NET 9.0  | prefix     | 2.255 ms | 0.0129 ms | 0.0121 ms |  0.27 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
|         |        |           |            |          |           |           |       |         |        |           |             |
| **Default** | **net100** | **.NET 10.0** | **words**      | **6.752 ms** | **0.0642 ms** | **0.0569 ms** |  **1.00** |    **0.01** |      **-** |  **78.15 KB** |        **1.00** |
| Ordinal | net100 | .NET 10.0 | words      | 2.033 ms | 0.0139 ms | 0.0130 ms |  0.30 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
| Default | net110 | .NET 11.0 | words      | 6.530 ms | 0.0426 ms | 0.0399 ms |  0.97 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net110 | .NET 11.0 | words      | 1.946 ms | 0.0287 ms | 0.0268 ms |  0.29 |    0.00 | 3.9063 |  78.21 KB |        1.00 |
| Default | net80  | .NET 8.0  | words      | 7.020 ms | 0.0619 ms | 0.0579 ms |  1.04 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net80  | .NET 8.0  | words      | 1.775 ms | 0.0109 ms | 0.0102 ms |  0.26 |    0.00 | 5.8594 |  78.21 KB |        1.00 |
| Default | net90  | .NET 9.0  | words      | 6.893 ms | 0.0381 ms | 0.0357 ms |  1.02 |    0.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net90  | .NET 9.0  | words      | 1.854 ms | 0.0182 ms | 0.0170 ms |  0.27 |    0.00 | 5.8594 |  78.21 KB |        1.00 |
