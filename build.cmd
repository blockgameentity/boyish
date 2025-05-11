@echo off

REM TODO: make lunar and edgesharp also build by itself.

cd src\web
bun install
bun pm trust --all
bun run build
cd dist
7z a -r app.zip *.*
move app.zip ..\..\boyish\app.zip
cd ..\..\gtfomsgbox
cargo build --release
cd ..\boyish
dotnet publish -r win-x64 -c Release /p:IncludeNativeLibrariesForSelfExtract=true
cd ..\..
mkdir dist
move src\boyish\bin\Release\net9.0-windows\win-x64\publish\boyish.exe dist\boyish.exe
pause
exit