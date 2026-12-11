namespace ExcelClone.Io;

// The terminal the program writes to and reads from, used like Console.
// Program sets it to SystemTerminal, and the browser to a BufferTerminal.
public static class Terminal
{
    public static ITerminal Current { get; set; } = null!;

    public static ConsoleColor ForegroundColor
    {
        get => Current.ForegroundColor;
        set => Current.ForegroundColor = value;
    }

    public static bool CursorVisible
    {
        get => Current.CursorVisible;
        set => Current.CursorVisible = value;
    }

    public static void Write(string text) => Current.Write(text);

    public static void WriteLine(string text) => Current.WriteLine(text);

    public static void WriteLine() => Current.WriteLine();

    public static void Clear() => Current.Clear();

    public static void SetCursorPosition(int left, int top) => Current.SetCursorPosition(left, top);

    public static void ResetColor() => Current.ResetColor();

    public static Task<ConsoleKeyInfo> ReadKeyAsync() => Current.ReadKeyAsync();
}
