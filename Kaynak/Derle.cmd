@echo off
cd /d "%~dp0.."
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.Security.dll /r:System.Web.Extensions.dll /target:winexe /out:Puffy.exe /r:System.Data.dll Kaynak\Puffy.cs Kaynak\Editor.cs Kaynak\Lang.cs

