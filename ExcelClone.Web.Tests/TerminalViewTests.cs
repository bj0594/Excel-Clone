using Bunit;
using ExcelClone.Io;
using ExcelClone.Web.Components;
using Microsoft.AspNetCore.Components.Web;

namespace ExcelClone.Web.Tests;

// Renders TerminalView with a BufferTerminal, so the tests can write to it and press keys.
public class TerminalViewTests : BunitContext
{
    private readonly BufferTerminal _terminal = new(20, 4);

    [Fact]
    public void TerminalView_TwoLinesOfText_ShowsEachLine()
    {
        // Arrange
        _terminal.WriteLine("hello");
        _terminal.Write("world");

        // Act
        var view = Render<TerminalView>(parameters => parameters.Add(v => v.Terminal, _terminal));

        // Assert
        Assert.Equal(new[] { "hello", "world" }, view.FindAll(".screen .line").Select(line => line.TextContent));
    }

    [Fact]
    public void TerminalView_ColouredText_GetsTheColourAsAClass()
    {
        // Arrange
        _terminal.ForegroundColor = ConsoleColor.Yellow;
        _terminal.Write("ab");

        // Act
        var view = Render<TerminalView>(parameters => parameters.Add(v => v.Terminal, _terminal));

        // Assert
        Assert.Equal("ab", view.Find(".line span.c-yellow").TextContent);
    }
}
