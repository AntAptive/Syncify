@echo off
setlocal EnableExtensions DisableDelayedExpansion
set "EXIT_CODE=1"
pushd "%~dp0" || goto finish

:: Default deployment settings for contributors without local configuration.
set "SYNCIFY_DEPLOY_STANDARD=1"
set "SYNCIFY_DEPLOY_PORTABLE="
set "SYNCIFY_OBS_ROOT="
set "STANDARD_PLUGIN_BIN=%ProgramData%\obs-studio\plugins\Syncify\bin\64bit"

:: Optional per-developer configuration.
if exist "Build.local.cmd" (
    call "Build.local.cmd" || goto fail
)
:: A configured portable root enables deployment unless explicitly disabled.
if not defined SYNCIFY_DEPLOY_PORTABLE (
    if defined SYNCIFY_OBS_ROOT (
        set "SYNCIFY_DEPLOY_PORTABLE=1"
    ) else (
        set "SYNCIFY_DEPLOY_PORTABLE=0"
    )
)

set "CS_OUTPUT=Syncify\bin\Release\net10.0\win-x64\publish"
set "QT_OUTPUT=Syncify.Qt\build\Release"

if /i "%~1"=="clean" goto clean

:: Determine which configured deployment targets are available.
:: Missing portable installations are silently skipped.
set "PORTABLE_AVAILABLE=0"
if "%SYNCIFY_DEPLOY_PORTABLE%"=="1" if defined SYNCIFY_OBS_ROOT (
    if exist "%SYNCIFY_OBS_ROOT%\bin\64bit\obs64.exe" set "PORTABLE_AVAILABLE=1"
)

:: OBS must be closed when deploying, but build-only mode is allowed.
if "%SYNCIFY_DEPLOY_STANDARD%"=="1" goto check_obs
if "%PORTABLE_AVAILABLE%"=="1" goto check_obs
goto build

:check_obs
tasklist /FI "IMAGENAME eq obs64.exe" /NH | find /I "obs64.exe" >nul
if not errorlevel 1 (
    echo ERROR: Please close all OBS instances before deploying.
    goto fail
)

:build

if /i "%~1"=="rebuild" (
    call :clean_outputs || goto fail
)

:: Configure CMake
echo [1/4] Configuring Syncify.Qt...
cmake -S Syncify.Qt -B Syncify.Qt/build -G "Visual Studio 18 2026" -A x64 || goto fail

:: Build C++
echo [2/4] Building Syncify.Qt...
cmake --build Syncify.Qt/build --config Release || goto fail

:: Publish C#
echo [3/4] Publishing Syncify...
dotnet publish Syncify/Syncify.csproj -c Release -r win-x64 || goto fail

:: Deploy to each enabled target independently.
echo [4/4] Processing deployment targets...
set "DEPLOYED=0"

:: Standard OBS installation (legacy layout for OBS 32 compatibility).
if "%SYNCIFY_DEPLOY_STANDARD%"=="1" (
    echo Deploying to standard OBS...
    echo   "%STANDARD_PLUGIN_BIN%"
    call :deploy "%STANDARD_PLUGIN_BIN%" || goto fail
    set "DEPLOYED=1"
)

:: Portable OBS 33+ installation (new plugin layout).
:: No deployment or error is generated if the installation is absent.
if "%PORTABLE_AVAILABLE%"=="1" (
    echo Deploying to portable OBS...
    echo   "%SYNCIFY_OBS_ROOT%\plugins\Syncify"
    call :deploy "%SYNCIFY_OBS_ROOT%\plugins\Syncify" || goto fail
    set "DEPLOYED=1"
)

echo.
echo ===============================
if "%DEPLOYED%"=="1" (
    echo   Syncify built and deployed!
) else (
    echo   Syncify build complete.
)
echo ===============================

goto success

:deploy
if not exist "%~1\native\" (
    mkdir "%~1\native" || exit /b 1
)
copy /Y "%CS_OUTPUT%\Syncify.dll" "%~1\Syncify.dll" || exit /b 1
copy /Y "%QT_OUTPUT%\Syncify.Qt.dll" "%~1\native\Syncify.Qt.dll" || exit /b 1
exit /b 0

:clean
call :clean_outputs || goto fail
goto success

:clean_outputs
echo Cleaning Syncify...
dotnet clean Syncify/Syncify.csproj -c Release -r win-x64 || exit /b 1

if exist "Syncify.Qt\build\CMakeCache.txt" (
    cmake --build Syncify.Qt/build --config Release --target clean || exit /b 1
)
exit /b 0

:fail
echo.
echo ERROR: Syncify build or deployment failed.
set "EXIT_CODE=1"
goto end

:success
set "EXIT_CODE=0"

:end
popd

:finish
:: Delay only on final exit, including when launched from Visual Studio.
:: PowerShell sleep also works when standard input is redirected.
powershell.exe -NoProfile -NonInteractive -Command "Start-Sleep -Seconds 2" >nul
exit /b %EXIT_CODE%
