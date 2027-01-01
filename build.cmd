@echo off
setlocal

rem Build Platormer32 without opening Visual Studio.
rem Usage: build.cmd [Debug|Release]  (default: Release)

set "CONFIG=%~1"
if "%CONFIG%"=="" set "CONFIG=Release"

set "MSBUILD="
for %%P in (
  "C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
  "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
  "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe"
  "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
  "C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe"
) do (
  if exist %%~P if not defined MSBUILD (
    if %%~nxP==vswhere.exe (
      for /f "usebackq tokens=*" %%I in (`"%%~P" -latest -products * -requires Microsoft.Component.MSBuild -property installationPath`) do (
        if exist "%%I\MSBuild\Current\Bin\MSBuild.exe" set "MSBUILD=%%I\MSBuild\Current\Bin\MSBuild.exe"
      )
    ) else (
      set "MSBUILD=%%~P"
    )
  )
)

if not defined MSBUILD (
  where msbuild >nul 2>&1
  if not errorlevel 1 set "MSBUILD=msbuild"
)

if not defined MSBUILD (
  where dotnet >nul 2>&1
  if not errorlevel 1 set "MSBUILD=dotnet msbuild"
)

if not defined MSBUILD (
  echo ERROR: MSBuild not found. Install Visual Studio Build Tools or the .NET SDK.
  exit /b 1
)

echo Building Platormer32.sln [%CONFIG%] using %MSBUILD%
if "%MSBUILD%"=="dotnet msbuild" (
  dotnet msbuild "%~dp0Platormer32.sln" /nologo /m /p:Configuration=%CONFIG% /p:Platform="Any CPU" /verbosity:minimal
) else (
  "%MSBUILD%" "%~dp0Platormer32.sln" /nologo /m /p:Configuration=%CONFIG% /p:Platform="Any CPU" /verbosity:minimal
)
set "RC=%ERRORLEVEL%"

if not "%RC%"=="0" (
  echo.
  echo BUILD FAILED ^(exit code %RC%^).
) else (
  echo.
  echo BUILD SUCCEEDED: "%~dp0Platormer32\bin\%CONFIG%\Platormer32.exe"
)

exit /b %RC%
