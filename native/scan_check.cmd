@echo off
cd /d "%~dp0"
call "C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\VC\Auxiliary\Build\vcvars64.bat" >nul
if errorlevel 1 exit /b 1
ml64 /nologo /c /DSELFTEST /Fofront_native.obj front.asm || exit /b 1
cl /nologo /O2 /EHsc /std:c++17 scan_check.cpp front_native.obj || exit /b 1
scan_check.exe
