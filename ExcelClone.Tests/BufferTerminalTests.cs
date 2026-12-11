using ExcelClone.Io;

namespace ExcelClone.Tests;

// The screen in memory that the browser shows. No real console is needed.
public class BufferTerminalTests
{
    [Fact]
    public void Write_Text_PutsItAtTheCursor()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);

        // Act
        terminal.Write("ab");

        // Assert
        Assert.Equal("ab", terminal.Line(0));
    }

    [Fact]
    public void WriteLine_Text_NextWriteStartsOnTheNextLine()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);

        // Act
        terminal.WriteLine("ab");
        terminal.Write("c");

        // Assert
        Assert.Equal("ab", terminal.Line(0));
        Assert.Equal("c", terminal.Line(1));
    }

    [Fact]
    public void SetCursorPosition_ThenWrite_WritesOverWhatIsThere()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);
        terminal.Write("abc");

        // Act
        terminal.SetCursorPosition(1, 0);
        terminal.Write("X");

        // Assert
        Assert.Equal("aXc", terminal.Line(0));
    }

    [Fact]
    public void Clear_AfterText_EmptiesTheScreenAndStartsAtTheTop()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);
        terminal.WriteLine("ab");
        terminal.Write("cd");

        // Act
        terminal.Clear();
        terminal.Write("e");

        // Assert
        Assert.Equal("e", terminal.Line(0));
        Assert.Equal("", terminal.Line(1));
    }

    [Fact]
    public void Write_PastTheRightEdge_GoesOnOnTheNextLine()
    {
        // Arrange
        var terminal = new BufferTerminal(3, 2);

        // Act
        terminal.Write("abcd");

        // Assert
        Assert.Equal("abc", terminal.Line(0));
        Assert.Equal("d", terminal.Line(1));
    }

    [Fact]
    public void Write_BelowTheLastLine_IsLeftOut()
    {
        // Arrange
        var terminal = new BufferTerminal(3, 2);

        // Act
        terminal.Write("abcdefgh");

        // Assert
        Assert.Equal("abc", terminal.Line(0));
        Assert.Equal("def", terminal.Line(1));
    }

    [Fact]
    public void Segments_TextInTwoColours_GivesOnePartPerColour()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);
        terminal.ForegroundColor = ConsoleColor.Yellow;
        terminal.Write("ab");
        terminal.ResetColor();
        terminal.Write("c");

        // Act
        List<TerminalSegment> segments = terminal.Segments(0);

        // Assert
        Assert.Equal(
            new[] { new TerminalSegment("ab", ConsoleColor.Yellow, false), new TerminalSegment("c", BufferTerminal.DefaultColor, false) },
            segments);
    }

    [Fact]
    public void Segments_CursorVisible_MarksTheCursorCell()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);
        terminal.CursorVisible = true;
        terminal.Write("ab");

        // Act
        terminal.SetCursorPosition(1, 0);

        // Assert
        Assert.Equal(
            new[] { new TerminalSegment("a", BufferTerminal.DefaultColor, false), new TerminalSegment("b", BufferTerminal.DefaultColor, true) },
            terminal.Segments(0));
    }

    [Fact]
    public async Task ReadKeyAsync_NoKeyYet_WaitsUntilAKeyIsPressed()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);
        var enter = new ConsoleKeyInfo('\r', ConsoleKey.Enter, false, false, false);

        // Act
        Task<ConsoleKeyInfo> read = terminal.ReadKeyAsync();
        bool doneBefore = read.IsCompleted;
        terminal.Press(enter);

        // Assert
        Assert.False(doneBefore);
        Assert.Equal(enter, await read);
    }

    [Fact]
    public async Task ReadKeyAsync_KeyPressedBefore_GivesItAtOnce()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);
        var y = new ConsoleKeyInfo('y', ConsoleKey.Y, false, false, false);
        terminal.Press(y);

        // Act
        Task<ConsoleKeyInfo> read = terminal.ReadKeyAsync();

        // Assert
        Assert.True(read.IsCompleted);
        Assert.Equal(y, await read);
    }

    [Fact]
    public void ReadKeyAsync_NoKeyYet_TellsThatItIsWaiting()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);
        bool waiting = false;
        terminal.WaitingForKey += () => waiting = true;

        // Act
        _ = terminal.ReadKeyAsync();

        // Assert
        Assert.True(waiting);
    }
}
