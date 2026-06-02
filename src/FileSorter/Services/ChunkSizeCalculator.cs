using System;

namespace FileSorter.Services;

public static class ChunkSizeCalculator
{
    public static int Calculate()
    {
        var availableRamMb = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024 / 1024;
        var chunkSizeMb = (int)(availableRamMb * 0.6 / 4);
        chunkSizeMb = Math.Clamp(chunkSizeMb, 128, 512);
        return chunkSizeMb;
    }
}