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
}
