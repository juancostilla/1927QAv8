@echo off
REM Build the ems-app solution using MSBuild from the command line

REM Set path to MSBuild.exe (adjust if your Visual Studio version or path is different)
set MSBUILD_PATH="C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"

REM Build the solution in Debug configuration
%MSBUILD_PATH% ems-app.sln /t:Rebuild /p:Configuration=Debug

REM Pause to see output
pause
