@echo off
setlocal

set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "SRC=%~dp0BrowserSwitcher.cs"
set "OUT=%~dp0BrowserSwitcher.exe"
set "DST_DIR=%USERPROFILE%\Desktop"
set "DST=%DST_DIR%\BrowserSwitcher.exe"
set "LOG=%~dp0build_err.txt"

if not exist "%CSC%" (
    echo [ERR] csc.exe not found: %CSC%
    pause
    exit /b 1
)

if not exist "%SRC%" (
    echo [ERR] BrowserSwitcher.cs not found in: %~dp0
    pause
    exit /b 1
)

taskkill /f /im BrowserSwitcher.exe >nul 2>&1

"%CSC%" /nologo /target:winexe /out:"%OUT%" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "%SRC%" > "%LOG%" 2>&1

if errorlevel 1 (
    type "%LOG%"
    type "%LOG%" | clip
    echo.
    echo [FAIL] Error copied to clipboard.
    pause
    exit /b 1
)

del "%LOG%" >nul 2>&1

if exist "%DST_DIR%" (
    copy /y "%OUT%" "%DST%" >nul
    if errorlevel 1 (
        echo [WARN] Build succeeded, but Desktop copy failed: %DST%
        pause
        exit /b 1
    )
    echo [OK] Build and Desktop copy succeeded.
) else (
    echo [OK] Build succeeded, but Desktop path not found: %DST_DIR%
)

timeout /t 2 >nul 2>&1
exit /b 0