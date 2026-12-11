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

    [Fact]
    public void TerminalView_CursorVisible_MarksTheCursor()
    {
        // Arrange
        _terminal.CursorVisible = true;
        _terminal.Write("ab");

        // Act
        var view = Render<TerminalView>(parameters => parameters.Add(v => v.Terminal, _terminal));

        // Assert
        Assert.Single(view.FindAll(".cursor"));
    }

    [Fact]
    public async Task TerminalView_KeyDown_PressesTheKey()
    {
        // Arrange
        var view = Render<TerminalView>(parameters => parameters.Add(v => v.Terminal, _terminal));
        Task<ConsoleKeyInfo> read = _terminal.ReadKeyAsync();

        // Act
        view.Find(".terminal").KeyDown(new KeyboardEventArgs { Key = "ArrowUp" });

        // Assert
        Assert.Equal(ConsoleKey.UpArrow, (await read).Key);
    }

    [Fact]
    public async Task TerminalView_TouchKey_PressesTheKey()
    {
        // Arrange
        var view = Render<TerminalView>(parameters => parameters.Add(v => v.Terminal, _terminal));
        Task<ConsoleKeyInfo> read = _terminal.ReadKeyAsync();

        // Act
        view.Find("button[data-key=Enter]").Click();

        // Assert
        Assert.Equal(ConsoleKey.Enter, (await read).Key);
    }

    [Fact]
    public async Task TerminalView_TextTypedAndSent_PressesEachCharacter()
    {
        // Arrange
        var view = Render<TerminalView>(parameters => parameters.Add(v => v.Terminal, _terminal));

        // Act
        view.Find("input.type-box").Input("ab");
        view.Find("button.send").Click();

        // Assert
        Assert.Equal('a', (await _terminal.ReadKeyAsync()).KeyChar);
        Assert.Equal('b', (await _terminal.ReadKeyAsync()).KeyChar);
    }

    [Fact]
    public void TerminalView_TerminalWaitsForAKey_ShowsWhatWasWritten()
    {
        // Arrange
        var view = Render<TerminalView>(parameters => parameters.Add(v => v.Terminal, _terminal));

        // Act
        _terminal.Write("later");
        _ = _terminal.ReadKeyAsync();

        // Assert
        view.WaitForAssertion(() => Assert.Equal("later", view.Find(".line").TextContent));
    }
}
