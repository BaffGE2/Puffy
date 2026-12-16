@echo off
setlocal
pushd "%~dp0.." || exit /b 1
if not exist "Motor\node.exe" (
  echo Motor\node.exe gerekli - Node.js 24 x64 required in Motor\node.exe.
  goto failed
)
"Motor\node.exe" "Kaynak\icon.cjs" || goto failed
if not exist "build\" mkdir "build"
if not exist "build\" goto failed
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /win32icon:Puffy.ico /codepage:65001 /r:System.Security.dll /r:System.Web.Extensions.dll /target:winexe /out:build\Puffy.exe /r:System.Data.dll Kaynak\Puffy.cs Kaynak\Arayuz.cs Kaynak\Bildirim.cs Kaynak\Efekt.cs Kaynak\Editor.cs Kaynak\Lang.cs Kaynak\Ayar.cs Kaynak\Rapor.cs Kaynak\Karakter.cs Kaynak\Surum.cs Kaynak\Taslak.cs Kaynak\Demo.cs
if errorlevel 1 goto failed
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; Start-Sleep -Seconds 5; $src=(Resolve-Path -LiteralPath 'build\Puffy.exe').Path; $app=Start-Process -FilePath $src -ArgumentList '--test-report' -WindowStyle Hidden -Wait -PassThru; if($app.ExitCode -ne 0){exit 1}; $dst=Join-Path (Get-Location) 'Puffy.exe'; if([IO.File]::Exists($dst)){[IO.File]::Replace($src,$dst,[System.Management.Automation.Language.NullString]::Value)}else{[IO.File]::Move($src,$dst)}"
if errorlevel 1 goto failed
popd
exit /b 0
:failed
echo Derleme durdu - Build stopped.
popd
exit /b 1
