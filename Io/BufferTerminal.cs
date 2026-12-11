namespace ExcelClone.Io;

// A terminal that keeps the screen in memory, so the browser can show it
// and the tests can read it. The keys come in with Press.
public class BufferTerminal : ITerminal
{
    public const ConsoleColor DefaultColor = ConsoleColor.Gray;

    private readonly char[,] _characters;
    private readonly ConsoleColor[,] _colors;

    public BufferTerminal(int width, int height)
    {
        Width = width;
        Height = height;
        _characters = new char[height, width];
        _colors = new ConsoleColor[height, width];
        Fill();
    }

    public int Width { get; }
    public int Height { get; }
    public int CursorLeft { get; private set; }
    public int CursorTop { get; private set; }
    public ConsoleColor ForegroundColor { get; set; } = DefaultColor;
    public bool CursorVisible { get; set; }

    // Raised when the program waits for a key: then the screen is ready to be shown.
    public event Action? WaitingForKey;

    public void Write(string text) => throw new NotImplementedException();

    public void WriteLine(string text) => throw new NotImplementedException();

    public void WriteLine() => throw new NotImplementedException();

    public void Clear() => throw new NotImplementedException();

    public void SetCursorPosition(int left, int top) => throw new NotImplementedException();

    public void ResetColor() => throw new NotImplementedException();

    public Task<ConsoleKeyInfo> ReadKeyAsync() => throw new NotImplementedException();

    public void Press(ConsoleKeyInfo key) => throw new NotImplementedException();

    public string Line(int top) => throw new NotImplementedException();

    public List<TerminalSegment> Segments(int top) => throw new NotImplementedException();

    private void Fill()
    {
        for (int top = 0; top < Height; top++)
        {
            for (int left = 0; left < Width; left++)
            {
                _characters[top, left] = ' ';
                _colors[top, left] = DefaultColor;
            }
        }
    }
}
