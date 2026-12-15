@echo off
cd /d "%~dp0.."
Motor\node.exe Kaynak\icon.cjs || exit /b 1
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /win32icon:Puffy.ico /codepage:65001 /r:System.Security.dll /r:System.Web.Extensions.dll /target:winexe /out:Puffy.exe /r:System.Data.dll Kaynak\Puffy.cs Kaynak\Editor.cs Kaynak\Lang.cs Kaynak\Ayar.cs Kaynak\Rapor.cs Kaynak\Karakter.cs