@echo off
rem HastaneYonetim.exe uygulamasini derler (.NET Framework 4.x ile birlikte gelen csc.exe kullanilir; ek kurulum gerekmez).
setlocal
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
cd /d "%~dp0"
"%CSC%" /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /out:HastaneYonetim.exe ^
  /win32icon:hastane.ico ^
  /r:System.dll /r:System.Core.dll /r:System.Data.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll ^
  src\*.cs
if errorlevel 1 (echo. & echo DERLEME HATASI & pause & exit /b 1)
echo Derleme tamamlandi: %~dp0HastaneYonetim.exe
endlocal
