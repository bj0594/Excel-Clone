namespace ExcelClone.Io;

// The real console, for when the program runs in a terminal.
public class SystemTerminal : ITerminal
{
    private bool _cursorVisible = true;

    public ConsoleColor ForegroundColor
    {
        get => Console.ForegroundColor;
        set => Console.ForegroundColor = value;
    }

    // Console.CursorVisible can only be read on Windows, so the value is kept here.
    public bool CursorVisible
    {
        get => _cursorVisible;
        set
        {
            _cursorVisible = value;
            Console.CursorVisible = value;
        }
    }

    public void Write(string text) => Console.Write(text);

    public void WriteLine(string text) => Console.WriteLine(text);

    public void WriteLine() => Console.WriteLine();

    public void Clear() => Console.Clear();

    public void SetCursorPosition(int left, int top) => Console.SetCursorPosition(left, top);

    public void ResetColor() => Console.ResetColor();

    public Task<ConsoleKeyInfo> ReadKeyAsync() => Task.FromResult(Console.ReadKey(true));
}
