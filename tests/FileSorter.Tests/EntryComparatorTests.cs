using System;
using System.Linq;
using FileSorter.Models;
using Xunit;

namespace FileSorter.Tests;

public class EntryComparatorTests
{
    [Fact]
    public void SortOrder_ByTextFirst_ThenByNumber()
    {
        var entries = new[]
        {
            new Entry(415, "Apple"),
            new Entry(30432, "Something something something"),
            new Entry(1, "Apple"),
            new Entry(32, "Cherry is the best"),
            new Entry(2, "Banana is yellow"),
        };
 
        var sorted = entries.OrderBy(e => e.Text, StringComparer.Ordinal)
            .ThenBy(e => e.Number)
            .ToArray();
 
        Assert.Equal(1,     sorted[0].Number);
        Assert.Equal("Apple", sorted[0].Text);
 
        Assert.Equal(415,   sorted[1].Number);
        Assert.Equal("Apple", sorted[1].Text);
 
        Assert.Equal(2,     sorted[2].Number);
        Assert.Equal(32,    sorted[3].Number);
        Assert.Equal(30432, sorted[4].Number);
    }
 
    [Fact]
    public void SameText_SortsSmallestNumberFirst()
    {
        var a = new Entry(100, "Banana");
        var b = new Entry(1, "Banana");
 
        var sorted = new[] { a, b }
            .OrderBy(e => e.Text, StringComparer.Ordinal)
            .ThenBy(e => e.Number)
            .ToArray();
 
        Assert.Equal(1, sorted[0].Number);
    }
}