using System;
using System.IO;
using System.Text;

Console.WriteLine("=== File Generator ===\n");

Console.Write("Size (GB): ");
var targetSizeGb = int.Parse(Console.ReadLine()!);

var outputFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"input_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

Console.WriteLine($"\nGenerating {targetSizeGb} GB file...\n");

var phrases = new[]
{
    "Apple", "Banana", "Orange", "Cherry", "Peach",
    "Mango", "Watermelon", "Pineapple", "Lemon", "Strawberry",
    "Blueberry", "Raspberry", "Blackberry", "Cranberry", "Gooseberry",
    "Elderberry", "Mulberry", "Boysenberry", "Loganberry", "Cloudberry",
    "Apricot", "Avocado", "Coconut", "Dragonfruit", "Durian",
    "Fig", "Grape", "Guava", "Jackfruit", "Kiwi",
    "Kumquat", "Lychee", "Mandarin", "Nectarine", "Papaya",
    "Passionfruit", "Persimmon", "Plum", "Pomelo", "Quince",
    "Starfruit", "Tamarind", "Tangerine", "Ugli", "Yuzu"
};

var random = new Random();
long targetBytes = targetSizeGb * 1024L * 1024L * 1024L;
long writtenBytes = 0;
long lastReportedMb = 0;

var sw = System.Diagnostics.Stopwatch.StartNew();

try
{
    await using var stream = new FileStream(
        outputFile,
        FileMode.Create,
        FileAccess.Write,
        FileShare.None,
        bufferSize: 1024 * 1024,
        useAsync: true);

    await using var writer = new StreamWriter(stream, Encoding.UTF8);

    while (writtenBytes < targetBytes)
    {
        var line = $"{random.Next()}. {phrases[random.Next(phrases.Length)]}";
        await writer.WriteLineAsync(line);
        writtenBytes += Encoding.UTF8.GetByteCount(line) + Environment.NewLine.Length;

        var currentMb = writtenBytes / 1024 / 1024;
        if (currentMb - lastReportedMb >= 100)
        {
            lastReportedMb = currentMb;
            Console.Write(".");
        }
    }

    Console.WriteLine($"\n\nDone. {writtenBytes / 1024 / 1024:N0} MB written in {sw.Elapsed.TotalSeconds:F1}s");
    Console.WriteLine("\n--- Copy this path, you will need it in the Sorter ---");
    Console.WriteLine(outputFile);
    Console.WriteLine("------------------------------------------------------");
}
catch (Exception ex)
{
    Console.WriteLine($"\nException: {ex.Message}");
}

Console.WriteLine("\nPress Enter to close...");
Console.ReadLine();