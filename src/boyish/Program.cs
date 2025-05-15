using System.Diagnostics;
using System.Runtime.InteropServices;
using boyish;
using Lunar;
using Lunar.SymbolResolution;

await Checker.EnsureBoiiiFiles();
SymbolDownloader.FindOrDownloadNtdllSymbols(Architecture.X64);
var binaryArray = EmbeddedResources.GetMemoryBytes("boiii.exe");
Checker.EnsureBoiiiBinary(binaryArray);

var proc = args.Length >= 2 ? Process.Start("boiii.exe", args) : Process.Start("boiii.exe");
var mapper = new LibraryMapper(proc, EmbeddedResources.GetMemoryBytes("gtfomsgbox.dll"));

mapper.MapLibrary();