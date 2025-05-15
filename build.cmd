@echo off

REM TODO: make lunar also build by itself.

cd src\gtfomsgbox
cargo build --release
cd ..\boyish
dotnet publish -r win-x64 -c Release --no-self-contained /p:IncludeNativeLibrariesForSelfExtract=true
cd ..\..
mkdir dist
move src\boyish\bin\Release\net9.0-windows\win-x64\publish\boyish.exe dist\boyish.exe
pause
exit