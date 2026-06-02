using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FileSorter.Models;

namespace FileSorter.Services;

public class ChunkCreator
{
    private readonly long _chunkSizeBytes;
 
    public ChunkCreator(int chunkSizeMb)
    {
        _chunkSizeBytes = chunkSizeMb * 1024L * 1024L;
    }
 
    public async Task<List<string>> CreateAsync(string inputFile)
    {
        var pendingTasks = new List<Task<string>>();
 
        using var stream = new FileStream(inputFile, FileMode.Open, FileAccess.Read, FileShare.Read, 1024 * 1024, true);
        using var reader = new StreamReader(stream);
 
        var entries = new List<Entry>();
        long currentSize = 0;
        string? line;
 
        while ((line = await reader.ReadLineAsync()) != null)
        {
            int dotIndex = line.IndexOf(". ", StringComparison.Ordinal);
            if (dotIndex <= 0) continue;
 
            entries.Add(new Entry(long.Parse(line[..dotIndex]), line[(dotIndex + 2)..]));
            currentSize += Encoding.UTF8.GetByteCount(line);
 
            if (currentSize < _chunkSizeBytes)
                continue;
 
            // Main thread keeps reading while this chunk is being sorted and written
            var chunkToSort = entries.ToList();
            pendingTasks.Add(Task.Run(() => SaveChunkAsync(chunkToSort)));
 
            entries.Clear();
            currentSize = 0;
        }
 
        // Don't forget the last partial chunk
        if (entries.Count > 0)
            pendingTasks.Add(Task.Run(() => SaveChunkAsync(entries)));
 
        // Wait for all background sort/write tasks to complete
        var chunkFiles = await Task.WhenAll(pendingTasks);
 
        return chunkFiles.ToList();
    }
 
    private static async Task<string> SaveChunkAsync(List<Entry> entries)
    {
        // Sort happens on a thread pool thread — doesn't block IO
        entries.Sort((a, b) =>
        {
            var textCompare = string.Compare(a.Text, b.Text, StringComparison.Ordinal);
            return textCompare != 0 ? textCompare : a.Number.CompareTo(b.Number);
        });
 
        var tempFile = Path.GetTempFileName();
 
        await using var stream = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None, 1024 * 1024, true);
        await using var writer = new StreamWriter(stream);
 
        foreach (var entry in entries)
            await writer.WriteLineAsync($"{entry.Number}. {entry.Text}");
 
        return tempFile;
    }
}