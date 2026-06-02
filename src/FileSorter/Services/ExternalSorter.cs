using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace FileSorter.Services;

public class ExternalSorter
{
    private readonly ChunkCreator _chunkCreator;
    private readonly ChunkMerger _chunkMerger;

    public ExternalSorter(ChunkCreator chunkCreator, ChunkMerger chunkMerger)
    {
        _chunkCreator = chunkCreator;
        _chunkMerger = chunkMerger;
    }

    public async Task SortAsync(string inputFile, string outputFile)
    {
        var chunkFiles = new List<string>();
        try
        {
            chunkFiles = await _chunkCreator.CreateAsync(inputFile);
            await _chunkMerger.MergeAsync(chunkFiles, outputFile);
        }
        finally
        {
            foreach (var file in chunkFiles)
            {
                try
                {
                    if (File.Exists(file))
                        File.Delete(file);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex.Message}");
                }
            }
        }
    }
}