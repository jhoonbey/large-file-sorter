using System.IO;
using System.Threading.Tasks;
using FileSorter.Services;
using Xunit;
using System.Linq;

namespace FileSorter.Tests;

public class ExternalSorterIntegrationTests : IAsyncLifetime
{
    private string _inputFile = string.Empty;
    private string _outputFile = string.Empty;
 
    public Task InitializeAsync()
    {
        _inputFile = Path.GetTempFileName();
        _outputFile = Path.GetTempFileName();
        return Task.CompletedTask;
    }
 
    public Task DisposeAsync()
    {
        File.Delete(_inputFile);
        File.Delete(_outputFile);
        return Task.CompletedTask;
    }
 
    [Fact]
    public async Task Sort_SmallFile_MatchesExpectedOutput()
    {
        // Exact example from the task specification
        var input = """
            415. Apple
            30432. Something something something
            1. Apple
            32. Cherry is the best
            2. Banana is yellow
            """;
 
        await File.WriteAllTextAsync(_inputFile, input);
 
        // Small chunk size forces multiple chunks even on this tiny file
        var sorter = new ExternalSorter(new ChunkCreator(1), new ChunkMerger());
        await sorter.SortAsync(_inputFile, _outputFile);
 
        var lines = (await File.ReadAllLinesAsync(_outputFile))
            .Where(l => !string.IsNullOrEmpty(l))
            .ToArray();
 
        Assert.Equal("1. Apple",                             lines[0]);
        Assert.Equal("415. Apple",                           lines[1]);
        Assert.Equal("2. Banana is yellow",                  lines[2]);
        Assert.Equal("32. Cherry is the best",               lines[3]);
        Assert.Equal("30432. Something something something", lines[4]);
    }
 
    [Fact]
    public async Task Sort_EmptyFile_ProducesEmptyOutput()
    {
        await File.WriteAllTextAsync(_inputFile, string.Empty);
 
        var sorter = new ExternalSorter(new ChunkCreator(256), new ChunkMerger());
        await sorter.SortAsync(_inputFile, _outputFile);
 
        var content = await File.ReadAllTextAsync(_outputFile);
        Assert.True(string.IsNullOrWhiteSpace(content));
    }
 
    [Fact]
    public async Task Sort_SingleLine_ReturnsSameLine()
    {
        await File.WriteAllTextAsync(_inputFile, "42. Hello world");
 
        var sorter = new ExternalSorter(new ChunkCreator(256), new ChunkMerger());
        await sorter.SortAsync(_inputFile, _outputFile);
 
        var lines = (await File.ReadAllLinesAsync(_outputFile))
            .Where(l => !string.IsNullOrEmpty(l))
            .ToArray();
 
        Assert.Single(lines);
        Assert.Equal("42. Hello world", lines[0]);
    }
 
    [Fact]
    public async Task Sort_DuplicateStrings_SortsByNumberAscending()
    {
        var input = """
            300. Apple
            1. Apple
            50. Apple
            """;
 
        await File.WriteAllTextAsync(_inputFile, input);
 
        var sorter = new ExternalSorter(new ChunkCreator(256), new ChunkMerger());
        await sorter.SortAsync(_inputFile, _outputFile);
 
        var lines = (await File.ReadAllLinesAsync(_outputFile))
            .Where(l => !string.IsNullOrEmpty(l))
            .ToArray();
 
        Assert.Equal("1. Apple",   lines[0]);
        Assert.Equal("50. Apple",  lines[1]);
        Assert.Equal("300. Apple", lines[2]);
    }
}