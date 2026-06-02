using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FileSorter.Models;

namespace FileSorter.Services;

public class ChunkMerger
{
    public async Task MergeAsync(List<string> chunkFiles, string outputFile)
    {
        var readers = new List<StreamReader>();

        try
        {
            var comparer = Comparer<Entry>.Create((a, b) =>
            {
                var textCompare = string.Compare(a.Text, b.Text, StringComparison.Ordinal);
                return textCompare != 0 ? textCompare : a.Number.CompareTo(b.Number);
            });

            var queue = new PriorityQueue<(Entry Entry, StreamReader Reader), Entry>(comparer);

            // Seed the heap — one line from each chunk
            foreach (var file in chunkFiles)
            {
                var reader = new StreamReader(new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read, 1024 * 1024, true));
                readers.Add(reader);

                var line = await reader.ReadLineAsync();
                if (line == null) continue;

                int dotIndex = line.IndexOf(". ", StringComparison.Ordinal);
                if (dotIndex <= 0) continue;

                var entry = new Entry(long.Parse(line[..dotIndex]), line[(dotIndex + 2)..]);
                queue.Enqueue((entry, reader), entry);
            }

            await using var outputStream = new FileStream(outputFile, FileMode.Create, FileAccess.Write, FileShare.None, 1024 * 1024, true);
            await using var writer = new StreamWriter(outputStream);

            // Pop minimum, write it, push next from same reader
            while (queue.Count > 0)
            {
                var item = queue.Dequeue();
                await writer.WriteLineAsync($"{item.Entry.Number}. {item.Entry.Text}");

                var nextLine = await item.Reader.ReadLineAsync();
                if (nextLine == null) continue;

                var dotIndex = nextLine.IndexOf(". ", StringComparison.Ordinal);
                if (dotIndex <= 0) continue;

                var nextEntry = new Entry(long.Parse(nextLine[..dotIndex]), nextLine[(dotIndex + 2)..]);
                queue.Enqueue((nextEntry, item.Reader), nextEntry);
            }
        }
        finally
        {
            foreach (var reader in readers)
                reader.Dispose();
        }
    }
}