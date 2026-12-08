@echo off
setlocal EnableExtensions
pushd "%~dp0"

set "RUN_AFTER_BUILD=1"
if /I "%~1"=="build" set "RUN_AFTER_BUILD=0"

set "MSBUILD="
for /f "delims=" %%I in ('where msbuild.exe 2^>nul') do if not defined MSBUILD set "MSBUILD=%%I"

set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not defined MSBUILD if exist "%VSWHERE%" (
    for /f "usebackq delims=" %%I in (`"%VSWHERE%" -latest -products * -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe`) do if not defined MSBUILD set "MSBUILD=%%I"
)

if not defined MSBUILD (
    echo ERROR: MSBuild was not found.
    echo Install Visual Studio Build Tools with the .NET desktop build tools and the .NET Framework 4.6.1 targeting pack.
    goto :failed
)

set "NUGET="
for /f "delims=" %%I in ('where nuget.exe 2^>nul') do if not defined NUGET set "NUGET=%%I"
if not defined NUGET set "NUGET=%TEMP%\cosmos-nuget.exe"
if not exist "%NUGET%" (
    echo Downloading NuGet command-line tool...
    powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "try { Invoke-WebRequest -UseBasicParsing 'https://dist.nuget.org/win-x86-commandline/latest/nuget.exe' -OutFile '%TEMP%\cosmos-nuget.exe' } catch { Write-Error $_; exit 1 }"
    if errorlevel 1 (
        echo ERROR: NuGet could not be downloaded. Check your internet connection and try again.
        goto :failed
    )
)

echo Restoring Cosmos packages...
"%NUGET%" restore Cosmos.sln -NonInteractive -PackagesDirectory packages
if errorlevel 1 goto :failed

echo Building Cosmos for x64 Release...
"%MSBUILD%" Cosmos.sln /t:Cosmos-MIDI /m /p:Configuration=Release /p:Platform=x64 /verbosity:minimal
if errorlevel 1 goto :failed

set "APP_EXE=%~dp0Cosmos-MIDI\bin\x64\Release\Cosmos.exe"
if not exist "%APP_EXE%" (
    echo ERROR: Build completed but Cosmos.exe was not found at:
    echo "%APP_EXE%"
    goto :failed
)

echo.
echo Build succeeded: "%APP_EXE%"
if "%RUN_AFTER_BUILD%"=="1" (
    echo Launching Cosmos...
    start "Cosmos" "%APP_EXE%"
)
popd
exit /b 0

:failed
echo.
echo Cosmos build did not complete. Review the messages above.
popd
pause
exit /b 1
