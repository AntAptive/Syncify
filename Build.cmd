
@echo off
setlocal EnableExtensions
pushd "%~dp0" || exit /b 1

set "PLUGIN_DIR=%ProgramData%\obs-studio\plugins\Syncify"
set "CS_OUTPUT=Syncify\bin\Release\net10.0\win-x64\publish"
set "QT_OUTPUT=Syncify.Qt\build\Release"

if /i "%~1"=="clean" goto clean

:: Ensure OBS is closed
tasklist /FI "IMAGENAME eq obs64.exe" /NH | find /I "obs64.exe" >nul
if not errorlevel 1 (
    echo ERROR: Please close OBS before building.
    goto fail
)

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

:: Deploy
echo [4/4] Deploying Syncify...

if not exist "%PLUGIN_DIR%\bin\64bit\native\" (
    mkdir "%PLUGIN_DIR%\bin\64bit\native" || goto fail
)

copy /Y "%CS_OUTPUT%\Syncify.dll" "%PLUGIN_DIR%\bin\64bit\Syncify.dll" || goto fail
copy /Y "%QT_OUTPUT%\Syncify.Qt.dll" "%PLUGIN_DIR%\bin\64bit\native\Syncify.Qt.dll" || goto fail

echo.
echo ===============================
echo   Syncify built and deployed!
echo ===============================

popd
exit /b 0

:clean
call :clean_outputs || goto fail
popd
exit /b 0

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
popd
timeout /t 2 >nul
exit /b 1
