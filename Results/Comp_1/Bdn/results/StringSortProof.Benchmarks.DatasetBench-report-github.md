```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
Intel Core i9-10900KF CPU 3.70GHz, 1 CPU, 20 logical and 10 physical cores
.NET SDK 11.0.100-preview.5.26302.115
  [Host] : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  net100 : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  net110 : .NET 11.0.0 (11.0.0-preview.5.26302.115, 11.0.26.30315), X64 RyuJIT x86-64-v3
  net80  : .NET 8.0.30 (8.0.30, 8.0.3026.36720), X64 RyuJIT x86-64-v3
  net90  : .NET 9.0.19 (9.0.19, 9.0.1926.36724), X64 RyuJIT x86-64-v3


```
| Method  | Job    | Toolchain | Data       | Mean     | Error     | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|-------- |------- |---------- |----------- |---------:|----------:|----------:|------:|-------:|----------:|------------:|
| **Default** | **net100** | **.NET 10.0** | **diacritics** | **5.293 ms** | **0.0099 ms** | **0.0088 ms** |  **1.00** |      **-** |  **78.15 KB** |        **1.00** |
| Ordinal | net100 | .NET 10.0 | diacritics | 1.273 ms | 0.0011 ms | 0.0010 ms |  0.24 | 5.8594 |  78.21 KB |        1.00 |
| Default | net110 | .NET 11.0 | diacritics | 5.067 ms | 0.0107 ms | 0.0095 ms |  0.96 |      - |  78.15 KB |        1.00 |
| Ordinal | net110 | .NET 11.0 | diacritics | 1.253 ms | 0.0015 ms | 0.0013 ms |  0.24 | 5.8594 |  78.21 KB |        1.00 |
| Default | net80  | .NET 8.0  | diacritics | 5.677 ms | 0.0114 ms | 0.0107 ms |  1.07 |      - |  78.15 KB |        1.00 |
| Ordinal | net80  | .NET 8.0  | diacritics | 1.119 ms | 0.0012 ms | 0.0010 ms |  0.21 | 5.8594 |  78.21 KB |        1.00 |
| Default | net90  | .NET 9.0  | diacritics | 5.471 ms | 0.0045 ms | 0.0042 ms |  1.03 |      - |  78.15 KB |        1.00 |
| Ordinal | net90  | .NET 9.0  | diacritics | 1.152 ms | 0.0006 ms | 0.0005 ms |  0.22 | 5.8594 |  78.21 KB |        1.00 |
|         |        |           |            |          |           |           |       |        |           |             |
| **Default** | **net100** | **.NET 10.0** | **digits**     | **5.475 ms** | **0.0151 ms** | **0.0126 ms** |  **1.00** |      **-** |  **78.15 KB** |        **1.00** |
| Ordinal | net100 | .NET 10.0 | digits     | 1.231 ms | 0.0009 ms | 0.0008 ms |  0.22 | 5.8594 |  78.21 KB |        1.00 |
| Default | net110 | .NET 11.0 | digits     | 5.283 ms | 0.0043 ms | 0.0038 ms |  0.97 |      - |  78.15 KB |        1.00 |
| Ordinal | net110 | .NET 11.0 | digits     | 1.182 ms | 0.0010 ms | 0.0008 ms |  0.22 | 5.8594 |  78.21 KB |        1.00 |
| Default | net80  | .NET 8.0  | digits     | 5.877 ms | 0.0170 ms | 0.0159 ms |  1.07 |      - |  78.15 KB |        1.00 |
| Ordinal | net80  | .NET 8.0  | digits     | 1.197 ms | 0.0016 ms | 0.0015 ms |  0.22 | 5.8594 |  78.21 KB |        1.00 |
| Default | net90  | .NET 9.0  | digits     | 5.464 ms | 0.0053 ms | 0.0047 ms |  1.00 |      - |  78.15 KB |        1.00 |
| Ordinal | net90  | .NET 9.0  | digits     | 1.211 ms | 0.0024 ms | 0.0020 ms |  0.22 | 5.8594 |  78.21 KB |        1.00 |
|         |        |           |            |          |           |           |       |        |           |             |
| **Default** | **net100** | **.NET 10.0** | **long**       | **4.696 ms** | **0.0072 ms** | **0.0060 ms** |  **1.00** |      **-** |  **78.15 KB** |        **1.00** |
| Ordinal | net100 | .NET 10.0 | long       | 1.111 ms | 0.0009 ms | 0.0008 ms |  0.24 | 5.8594 |  78.21 KB |        1.00 |
| Default | net110 | .NET 11.0 | long       | 4.458 ms | 0.0029 ms | 0.0026 ms |  0.95 |      - |  78.15 KB |        1.00 |
| Ordinal | net110 | .NET 11.0 | long       | 1.025 ms | 0.0007 ms | 0.0006 ms |  0.22 | 5.8594 |  78.21 KB |        1.00 |
| Default | net80  | .NET 8.0  | long       | 5.133 ms | 0.0018 ms | 0.0014 ms |  1.09 |      - |  78.15 KB |        1.00 |
| Ordinal | net80  | .NET 8.0  | long       | 1.100 ms | 0.0011 ms | 0.0010 ms |  0.23 | 5.8594 |  78.21 KB |        1.00 |
| Default | net90  | .NET 9.0  | long       | 4.825 ms | 0.0220 ms | 0.0183 ms |  1.03 |      - |  78.15 KB |        1.00 |
| Ordinal | net90  | .NET 9.0  | long       | 1.133 ms | 0.0010 ms | 0.0008 ms |  0.24 | 5.8594 |  78.21 KB |        1.00 |
|         |        |           |            |          |           |           |       |        |           |             |
| **Default** | **net100** | **.NET 10.0** | **prefix**     | **6.677 ms** | **0.0471 ms** | **0.0417 ms** |  **1.00** |      **-** |  **78.15 KB** |        **1.00** |
| Ordinal | net100 | .NET 10.0 | prefix     | 1.303 ms | 0.0031 ms | 0.0027 ms |  0.20 | 5.8594 |  78.21 KB |        1.00 |
| Default | net110 | .NET 11.0 | prefix     | 6.344 ms | 0.0155 ms | 0.0129 ms |  0.95 |      - |  78.15 KB |        1.00 |
| Ordinal | net110 | .NET 11.0 | prefix     | 1.358 ms | 0.0015 ms | 0.0013 ms |  0.20 | 5.8594 |  78.21 KB |        1.00 |
| Default | net80  | .NET 8.0  | prefix     | 6.870 ms | 0.0103 ms | 0.0086 ms |  1.03 |      - |  78.15 KB |        1.00 |
| Ordinal | net80  | .NET 8.0  | prefix     | 1.325 ms | 0.0024 ms | 0.0021 ms |  0.20 | 5.8594 |  78.21 KB |        1.00 |
| Default | net90  | .NET 9.0  | prefix     | 6.687 ms | 0.0150 ms | 0.0140 ms |  1.00 |      - |  78.15 KB |        1.00 |
| Ordinal | net90  | .NET 9.0  | prefix     | 1.342 ms | 0.0026 ms | 0.0023 ms |  0.20 | 5.8594 |  78.21 KB |        1.00 |
|         |        |           |            |          |           |           |       |        |           |             |
| **Default** | **net100** | **.NET 10.0** | **words**      | **4.610 ms** | **0.0052 ms** | **0.0041 ms** |  **1.00** |      **-** |  **78.15 KB** |        **1.00** |
| Ordinal | net100 | .NET 10.0 | words      | 1.176 ms | 0.0028 ms | 0.0025 ms |  0.25 | 5.8594 |  78.21 KB |        1.00 |
| Default | net110 | .NET 11.0 | words      | 4.641 ms | 0.0082 ms | 0.0069 ms |  1.01 |      - |  78.15 KB |        1.00 |
| Ordinal | net110 | .NET 11.0 | words      | 1.092 ms | 0.0013 ms | 0.0011 ms |  0.24 | 5.8594 |  78.21 KB |        1.00 |
| Default | net80  | .NET 8.0  | words      | 5.000 ms | 0.0028 ms | 0.0022 ms |  1.08 |      - |  78.15 KB |        1.00 |
| Ordinal | net80  | .NET 8.0  | words      | 1.053 ms | 0.0025 ms | 0.0021 ms |  0.23 | 5.8594 |  78.21 KB |        1.00 |
| Default | net90  | .NET 9.0  | words      | 4.817 ms | 0.0291 ms | 0.0258 ms |  1.04 |      - |  78.15 KB |        1.00 |
| Ordinal | net90  | .NET 9.0  | words      | 1.047 ms | 0.0043 ms | 0.0036 ms |  0.23 | 5.8594 |  78.21 KB |        1.00 |
