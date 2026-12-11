namespace ExcelClone.Io;

// Turns a key from the browser (the key of a keyboard event, like "ArrowUp" or "a")
// into the ConsoleKeyInfo the program reads.
public static class BrowserKeys
{
    public static ConsoleKeyInfo? FromBrowser(string key, bool shift) => key switch
    {
        "ArrowUp" => Special(ConsoleKey.UpArrow, '\0', shift),
        "ArrowDown" => Special(ConsoleKey.DownArrow, '\0', shift),
        "ArrowLeft" => Special(ConsoleKey.LeftArrow, '\0', shift),
        "ArrowRight" => Special(ConsoleKey.RightArrow, '\0', shift),
        "Enter" => Special(ConsoleKey.Enter, '\r', shift),
        "Escape" => Special(ConsoleKey.Escape, '\u001b', shift),
        "Backspace" => Special(ConsoleKey.Backspace, '\b', shift),
        _ when key.Length == 1 => Character(key[0], shift),
        _ => null,
    };

    private static ConsoleKeyInfo Special(ConsoleKey key, char character, bool shift) =>
        new(character, key, shift, false, false);

    private static ConsoleKeyInfo Character(char character, bool shift)
    {
        char upper = char.ToUpperInvariant(character);
        ConsoleKey key =
            upper is >= 'A' and <= 'Z' ? ConsoleKey.A + (upper - 'A')
            : character is >= '0' and <= '9' ? ConsoleKey.D0 + (character - '0')
            : character == ' ' ? ConsoleKey.Spacebar
            : ConsoleKey.NoName;

        return new ConsoleKeyInfo(character, key, shift, false, false);
    }
}
