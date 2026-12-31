@echo off
cd /d "%~dp0"
call "C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\VC\Auxiliary\Build\vcvars64.bat" >nul
if errorlevel 1 exit /b 1
ml64 /nologo /c /Fofold.obj fold.asm || exit /b 1
ml64 /nologo /c /Foscope.obj scope.asm || exit /b 1
for %%n in (regions ships span order) do (
    ml64 /nologo /c /Fo%%n.obj %%n.asm || exit /b 1
)
python transfer_check.py || exit /b 1
cl /nologo /O2 /EHsc /std:c++17 logic_check.cpp order.obj ships.obj || exit /b 1
logic_check.exe || exit /b 1
