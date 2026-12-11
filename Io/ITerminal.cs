namespace ExcelClone.Io;

// What the program needs from a terminal: the same as Console, except that ReadKey is async,
// so the browser can wait for a key without stopping.
public interface ITerminal
{
    ConsoleColor ForegroundColor { get; set; }
    bool CursorVisible { get; set; }
    void Write(string text);
    void WriteLine(string text);
    void WriteLine();
    void Clear();
    void SetCursorPosition(int left, int top);
    void ResetColor();
    Task<ConsoleKeyInfo> ReadKeyAsync();
}
