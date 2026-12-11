using ExcelClone.Io;

namespace ExcelClone.Tests;

public class BrowserKeysTests
{
    [Theory]
    [InlineData("ArrowUp", ConsoleKey.UpArrow, '\0')]
    [InlineData("ArrowDown", ConsoleKey.DownArrow, '\0')]
    [InlineData("ArrowLeft", ConsoleKey.LeftArrow, '\0')]
    [InlineData("ArrowRight", ConsoleKey.RightArrow, '\0')]
    [InlineData("Enter", ConsoleKey.Enter, '\r')]
    [InlineData("Escape", ConsoleKey.Escape, '\u001b')]
    [InlineData("Backspace", ConsoleKey.Backspace, '\b')]
    [InlineData("y", ConsoleKey.Y, 'y')]
    [InlineData("7", ConsoleKey.D7, '7')]
    [InlineData("æ", ConsoleKey.NoName, 'æ')]
    public void FromBrowser_Key_GivesTheConsoleKeyAndCharacter(string browserKey, ConsoleKey key, char character)
    {
        // Act
        ConsoleKeyInfo? result = BrowserKeys.FromBrowser(browserKey, false);

        // Assert
        Assert.Equal<ConsoleKeyInfo?>(new ConsoleKeyInfo(character, key, false, false, false), result);
    }

    [Theory]
    [InlineData("Shift")]
    [InlineData("Tab")]
    [InlineData("F5")]
    public void FromBrowser_KeyWithoutACharacter_GivesNothing(string browserKey)
    {
        // Act
        ConsoleKeyInfo? result = BrowserKeys.FromBrowser(browserKey, false);

        // Assert
        Assert.Null(result);
    }
}
