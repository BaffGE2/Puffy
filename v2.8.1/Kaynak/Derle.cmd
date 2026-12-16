@echo off
cd /d "%~dp0.."
Motor\node.exe Kaynak\icon.cjs || exit /b 1
if not exist "build" mkdir "build" || exit /b 1
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /win32icon:Puffy.ico /codepage:65001 /r:System.Security.dll /r:System.Web.Extensions.dll /target:winexe /out:build\Puffy.exe /r:System.Data.dll Kaynak\Puffy.cs Kaynak\Arayuz.cs Kaynak\Bildirim.cs Kaynak\Editor.cs Kaynak\Lang.cs Kaynak\Ayar.cs Kaynak\Rapor.cs Kaynak\Karakter.cs Kaynak\Surum.cs Kaynak\Taslak.cs Kaynak\Demo.cs
if errorlevel 1 exit /b 1
powershell.exe -NoProfile -Command "Start-Sleep -Seconds 5; if (!(Test-Path -LiteralPath 'build\Puffy.exe')) { Write-Error 'Build output missing. Existing application preserved.'; exit 1 }; $app = Start-Process -FilePath 'build\Puffy.exe' -ArgumentList '--test-report' -WindowStyle Hidden -Wait -PassThru -ErrorAction Stop; if ($app.ExitCode -ne 0) { exit 1 }"
if errorlevel 1 exit /b 1
copy /y "build\Puffy.exe" "Puffy.exe" >nul || exit /b 1
