@echo off
rem hastane.accdb dosyasini sql\ klasorundeki betiklerden sifirdan olusturur.
rem Var olan hastane.accdb dosyasinin ustune yazilir.
chcp 65001 >nul
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0veritabanini_olustur.ps1"
pause
