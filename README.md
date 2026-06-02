# Large File Sorter

A .NET 8 solution for sorting very large text files (tested up to 100 GB) that don't fit in memory.

## The Problem

Given a large text file where each line follows the format:
```
<Number>. <String>
```

Sort it by:
1. String part — alphabetically
2. Number part — ascending (when strings are equal)

**Example input:**
```
415. Apple
30432. Something something something
1. Apple
32. Cherry is the best
2. Banana is yellow
```

**Expected output:**
```
1. Apple
415. Apple
2. Banana is yellow
32. Cherry is the best
30432. Something something something
```

---

## How It Works

Since the file is too large to load into memory, the solution uses **External Merge Sort** — a classic algorithm for sorting data that exceeds available RAM.

### Phase 1 — Chunk & Sort
- Reads the input file in configurable chunks (sytem calculates it based on RAM by default)
- Sorts each chunk in memory
- Writes each sorted chunk to a temp file on disk

### Phase 2 — K-Way Merge
- Opens all temp files simultaneously
- Uses a `PriorityQueue` (min-heap) to always pick the globally smallest line across all chunks in O(log K)
- Streams the merged result directly to the output file
- Cleans up all temp files when done

Memory usage stays constant regardless of file size — at most one chunk during Phase 1, and one line per chunk during Phase 2.

---

## Solution Structure

```
large-file-sorter/
├── src/
│   ├── FileGenerator/            # generates large test files
│   │   └── Program.cs
│   └── FileSorter/               # sorts the file
│       ├── Program.cs
│       ├── Models/
│       │   └── Entry.cs          # data model (Number + Text)
│       └── Services/
│           ├── ChunkCreator.cs   # Phase 1: split and sort chunks
│           ├── ChunkMerger.cs    # Phase 2: k-way merge
│           └── ExternalSorter.cs # orchestrator
└── tests/
    └── FileSorter.Tests/
        ├── EntryComparatorTests.cs
        ├── ExternalSorterIntegrationTests.cs
        ├── LineParserTests.cs

```

---

## Getting Started

### Requirements
- .NET 8 SDK
- Enough disk space for input file + temp chunks + output file

### 1. Generate a test file

Run the `FileGenerator` project:

```
=== File Generator ===

Size (GB): 1

Generating 1 GB file...

..........

Done. 1024 MB written in 38.2s

--- Copy this path, you will need it in the Sorter ---
C:\...\FileGenerator\bin\Debug\net8.0\input_20260601_142301.txt
------------------------------------------------------

Press Enter to close...
```

The file is created next to the `.exe`. Copy the path — you will need it in the Sorter.

### 2. Sort the file

Run the `FileSorter` project and paste the path from the Generator:

```
=== File Sorter ===

Paste your input file path:
> C:\...\FileGenerator\bin\Debug\net8.0\input_20260601_142301.txt

Input file: C:\...\input_20260601_142301.txt (1024 MB)

Chunk size MB (press enter to auto-detect):
>

--- Starting sort ---
  Input:      C:\...\input_20260601_142301.txt
  Output:     C:\...\FileSorter\bin\Debug\net8.0\sorted_20260601_143021.txt
  Chunk size: 256 MB
  Chunks count: ~4 chunks

Phase 1: splitting and sorting chunks, please wait...
Phase 2: merging done.

Completed in 42.1s

Sorted file is ready:
C:\...\FileSorter\bin\Debug\net8.0\sorted_20260601_143021.txt
----------------------------

Press Enter to close...
```

The sorted file is created next to the Sorter `.exe`.

### 3. Run tests

```bash
cd tests/FileSorter.Tests
dotnet test
```

---

## Key Technical Decisions

| Decision | Why |
|---|---|
| External merge sort | File doesn't fit in RAM — only solution |
| `PriorityQueue` for merge | O(log K) per line vs O(K) linear scan |
| `Task.WhenAll` in ChunkCreator | Chunks are sorted in parallel while main thread keeps reading — faster Phase 1 |
| `long` for Number | `random.Next()` can reach ~2 billion, safe with `long` |
| `IndexOf(". ")` not `IndexOf('.')` | Dots inside text (e.g. `99.9%`) would break parsing |
| 1 MB `FileStream` buffer | Reduces disk syscalls significantly on large files |
| `StringComparison.Ordinal` | Faster than culture-aware string comparison |
| `finally` for temp cleanup | Temp files are deleted even if an error occurs |
| Files created next to `.exe` | Easy to find on any machine, no path configuration needed |
| Auto chunk size `ChunkSizeCalculator `| Fixed chunk size breaks on low-RAM machines — auto-detection adapts to available RAM and CPU cores, keeping Task.WhenAll safe on any machine |

---

## Sharing the Executable

To share the app with someone who doesn't have .NET installed, publish as a self-contained single file:

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The output will be in:
```
bin/Release/net8.0/win-x64/publish/
```

Copy that single `.exe` to any Windows machine — no installation needed. Both the input and output files are created next to the `.exe` wherever it runs.

---

## Performance

Test sample on my machine:

| File size | Generate | Sort |
|---|---|---|
| 1 GB | ~4s | ~45s |
| 10 GB | ~1 min | ~11 min |
| 100 GB | ~7 min | ~77 min |

Actual times depend on disk speed, available RAM, and chunk size.
