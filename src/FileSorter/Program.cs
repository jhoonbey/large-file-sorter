using System;
using System.IO;
using FileSorter.Services;

Console.WriteLine("=== File Sorter ===\n");

Console.WriteLine("Paste your input file path:");
var inputFile = Console.ReadLine()!;

if (!File.Exists(inputFile))
{
    Console.WriteLine($"\nError: file not found -> {inputFile}");
    Console.WriteLine("\nPress Enter to close...");
    Console.ReadLine();
    return;
}

Console.WriteLine($"\nInput file: {inputFile} ({new FileInfo(inputFile).Length / 1024 / 1024:N0} MB)");
Console.Write("\nChunk size MB (press enter to auto-detect): ");
var chunkRead = Console.ReadLine();

var chunkSizeMb = string.IsNullOrWhiteSpace(chunkRead) ? ChunkSizeCalculator.Calculate() : int.Parse(chunkRead);
var outputFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"sorted_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

Console.WriteLine("\n--- Starting sort ---");
Console.WriteLine($"  Input:      {inputFile}");
Console.WriteLine($"  Output:     {outputFile}");
Console.WriteLine($"  Chunk size: {chunkSizeMb} MB");
Console.WriteLine($"  Chunks count: ~{new FileInfo(inputFile).Length / 1024 / 1024 / chunkSizeMb + 1} chunks");
Console.WriteLine();

var sw = System.Diagnostics.Stopwatch.StartNew();

try
{
    var chunkCreator = new ChunkCreator(chunkSizeMb);
    var chunkMerger = new ChunkMerger();
    var sorter = new ExternalSorter(chunkCreator, chunkMerger);
 
    Console.WriteLine("Phase 1: splitting and sorting chunks, please wait...");
    await sorter.SortAsync(inputFile, outputFile);
    Console.WriteLine("Phase 2: merging done.");
 
    Console.WriteLine($"\nCompleted in {sw.Elapsed.TotalSeconds:F1}s");
    Console.WriteLine("\nSorted file is ready:");
    Console.WriteLine(outputFile);
    Console.WriteLine("----------------------------");
}
catch (Exception ex)
{
    Console.WriteLine($"\nException: {ex.Message}");
}

Console.WriteLine("\nPress Enter to close...");
Console.ReadLine();