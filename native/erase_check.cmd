@echo off
cd /d "%~dp0"
call "C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\VC\Auxiliary\Build\vcvars64.bat" >nul
if errorlevel 1 exit /b 1
ml64 /nologo /c /Foerase.obj erase.asm || exit /b 1
cl /nologo /O2 /EHsc /std:c++17 erase_check.cpp erase.obj || exit /b 1
erase_check.exe
