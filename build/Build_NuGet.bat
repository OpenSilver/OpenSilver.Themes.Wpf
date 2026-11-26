@ECHO off

SETLOCAL

IF "%~1" == "--help" (
	GOTO :help
)

IF "%~1" == "-h" (
	GOTO :help
)

SET BUILD_DIR=%~dp0
SET SRC_DIR=%~dp0..\src\OpenSilver.Themes.Wpf\OpenSilver.Themes.Wpf
SET CFG=Release

REM Define the escape character for colored text
FOR /F %%a IN ('"prompt $E$S & echo on & for %%b in (1) do rem"') DO SET "ESC=%%a"

REM Define the PackageVersion, OpenSilverPkgVersion and OpenSilverWpfCompatPkgVersion variables
IF "%~1" == "" (
	SET /P PackageVersion="%ESC%[92mOpenSilver.Themes.Wpf version:%ESC%[0m "
	SET /P OpenSilverPkgVersion="%ESC%[92mOpenSilver version:%ESC%[0m "
	SET /P OpenSilverWpfCompatPkgVersion="%ESC%[92mOpenSilver.WpfCompat version:%ESC%[0m "
) ELSE (
	SET PackageVersion=%1
	IF "%~2" == "" (
		SET OpenSilverPkgVersion=%1
		SET OpenSilverWpfCompatPkgVersion=%1
	) ELSE (
		SET OpenSilverPkgVersion=%2
		IF "%~3" == "" (
			SET OpenSilverWpfCompatPkgVersion=%2
		) ELSE (
			SET OpenSilverWpfCompatPkgVersion=%3
		)
	)
)

ECHO. 
ECHO %ESC%[95mBuilding %ESC%[0m%CFG% %ESC%[95mconfiguration%ESC%[0m
ECHO. 
msbuild %SRC_DIR%\OpenSilver.Themes.Wpf.csproj -p:Configuration=%CFG%;OpenSilverVersion=%OpenSilverPkgVersion% -verbosity:minimal -restore

ECHO. 
ECHO %ESC%[95mPacking %ESC%[0mOpenSilver.Themes.Wpf %ESC%[95mNuGet package%ESC%[0m
ECHO. 
%BUILD_DIR%\nuget.exe pack %BUILD_DIR%\nuspec\OpenSilver.Themes.Wpf.nuspec -OutputDirectory "%BUILD_DIR%\output" -Properties "PackageVersion=%PackageVersion%;OpenSilverVersion=%OpenSilverPkgVersion%;OpenSilverWpfCompatVersion=%OpenSilverWpfCompatPkgVersion%;Configuration=%CFG%"

EXIT /b

:help
ECHO [1] OpenSilver.Themes.Wpf version
ECHO [2] OpenSilver version
ECHO [3] OpenSilver.WpfCompat version

ENDLOCAL