using ExcelClone.Io;
using ExcelClone.Input;
using ExcelClone.Models;

namespace ExcelClone.Tests;

// The program run against a BufferTerminal: keys in, screen out.
// Terminal.Current is shared, so these tests run one at a time.
[Collection("Terminal")]
public class ExcelCloneAppTests
{
    [Fact]
    public void RunAsync_Starts_ShowsTheWelcome()
    {
        // Arrange
        var terminal = new BufferTerminal(80, 25);
        Terminal.Current = terminal;

        // Act
        _ = ExcelCloneApp.RunAsync();

        // Assert
        Assert.Contains("EXCEL CLONE", terminal.Line(1));
    }

    [Fact]
    public async Task CreateAsync_EnterRightAway_GivesFourDataRowsAndThreeColumns()
    {
        // Arrange
        var terminal = new BufferTerminal(80, 25);
        Terminal.Current = terminal;
        terminal.Press(new ConsoleKeyInfo('\r', ConsoleKey.Enter, false, false, false));

        // Act
        TableSize size = await TableSetup.CreateAsync();

        // Assert
        Assert.Equal(new TableSize(4, 3, false), size);
    }
}
