@echo off
cd /d %~dp0

rem Полный прогон: сравнения на запись, порядок по культурам, сверка
rem ответов, замеры сразу на четырёх рантаймах и замеры на Stopwatch
rem в четырёх режимах.

dotnet --list-runtimes | findstr /c:"Microsoft.NETCore.App 8." >nul || goto nortm
dotnet --list-runtimes | findstr /c:"Microsoft.NETCore.App 9." >nul || goto nortm
dotnet --list-runtimes | findstr /c:"Microsoft.NETCore.App 10." >nul || goto nortm
dotnet --list-runtimes | findstr /c:"Microsoft.NETCore.App 11." >nul || goto no11

rem Отчёты прошлого прогона не удаляются сами, и два прогона смешиваются.
if exist BenchmarkDotNet.Artifacts rd /s /q BenchmarkDotNet.Artifacts
if exist Bdn rd /s /q Bdn

dotnet build -c Release
if errorlevel 1 goto fail

for %%F in (net8.0 net9.0 net10.0 net11.0) do call :reports %%F
if errorlevel 1 goto fail

rem Один прогон на четыре рантайма. Запуск идёт под net10.0: под net11.0
rem BenchmarkDotNet 0.15.8 падает на проверке, потому что такого рантайма
rem не знает. Цели заданы строками в BenchmarkConfig.
dotnet run -c Release -f net10.0 --no-build -- --filter * --artifacts Bdn
if errorlevel 1 goto fail

echo.
echo Gotovo:
echo   Bdn\results                  otchety BenchmarkDotNet: csv, md, html
echo   calls_netN.0.txt             sravnenij na zapis i sovpadenie poryadka
echo   orders_netN.0.txt            poryadok pri raznyh kulturah
echo   checks_netN.0.txt            sverka otvetov
echo   timing_netN.0.txt            zamer na Stopwatch
echo   timing_netN.0_nopgo.txt      to zhe bez dinamicheskogo profilya
echo   timing_netN.0_servergc.txt   to zhe na servernom sborshchike
echo   timing_netN.0_noicu.txt      to zhe bez ICU
pause
exit /b 0

:reports
set FW=%1
set EXE=bin\Release\%FW%\StringSortProof.exe
if not exist "%EXE%" exit /b 0

"%EXE%" calls > calls_%FW%.txt
"%EXE%" orders > orders_%FW%.txt

"%EXE%" checks > checks_%FW%.txt
if errorlevel 1 exit /b 1

"%EXE%" timing > timing_%FW%.txt

set DOTNET_TieredPGO=0
"%EXE%" timing > timing_%FW%_nopgo.txt
set DOTNET_TieredPGO=

set DOTNET_gcServer=1
"%EXE%" timing > timing_%FW%_servergc.txt
set DOTNET_gcServer=

rem Без ICU сравнение строк идёт по порядковым правилам: это отвечает
rem на вопрос, сколько из разницы приходится именно на культуру.
set DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1
"%EXE%" timing > timing_%FW%_noicu.txt
set DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=

echo Done reports %FW%
exit /b 0

:nortm
echo Ne najden runtime 8, 9 ili 10.
pause
exit /b 1

:no11
echo Ne najden runtime 11. Zamery idut na chetyre celi, on obyazatelen.
pause
exit /b 1

:fail
echo Progon ostanovlen.
pause
exit /b 1
