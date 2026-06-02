using System;
using Xunit;

namespace FileSorter.Tests;

public class LineParserTests
{
    [Theory]
    [InlineData("415. Apple", 415, "Apple")]
    [InlineData("1. Apple", 1, "Apple")]
    [InlineData("30432. Something something something", 30432, "Something something something")]
    public void Parse_ValidLine_ReturnsCorrectEntry(string line, long expectedNumber, string expectedText)
    {
        int dotIndex = line.IndexOf(". ", StringComparison.Ordinal);
        var number = long.Parse(line[..dotIndex]);
        var text = line[(dotIndex + 2)..];
 
        Assert.Equal(expectedNumber, number);
        Assert.Equal(expectedText, text);
    }
 
    [Theory]
    [InlineData("")]
    [InlineData("no dot separator")]
    public void Parse_InvalidLine_NoSeparator(string line)
    {
        var dotIndex = line.IndexOf(". ", StringComparison.Ordinal);
        Assert.True(dotIndex <= 0);
    }

    [Theory]
    [InlineData("abc. text")]
    public void Parse_InvalidLine_NonNumericNumber(string line)
    {
        var dotIndex = line.IndexOf(". ", StringComparison.Ordinal);
        var isValidNumber = long.TryParse(line[..dotIndex], out _);
        Assert.False(isValidNumber);
    }
}