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

    public void Write(string text)
    {
        foreach (char character in text)
        {
            if (CursorLeft >= Width)
            {
                NewLine();
            }

            if (CursorTop >= Height)
            {
                return;
            }

            _characters[CursorTop, CursorLeft] = character;
            _colors[CursorTop, CursorLeft] = ForegroundColor;
            CursorLeft++;
        }
    }

    public void WriteLine(string text)
    {
        Write(text);
        NewLine();
    }

    public void WriteLine() => WriteLine("");

    public void Clear()
    {
        Fill();
        CursorLeft = 0;
        CursorTop = 0;
    }

    public void SetCursorPosition(int left, int top)
    {
        CursorLeft = Math.Clamp(left, 0, Width - 1);
        CursorTop = Math.Clamp(top, 0, Height - 1);
    }

    public void ResetColor() => throw new NotImplementedException();

    public Task<ConsoleKeyInfo> ReadKeyAsync() => throw new NotImplementedException();

    public void Press(ConsoleKeyInfo key) => throw new NotImplementedException();

    // The text on one line, without the spaces at the end.
    public string Line(int top) => Text(top, 0, Width).TrimEnd();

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

    private void NewLine()
    {
        CursorLeft = 0;
        CursorTop++;
    }

    private string Text(int top, int start, int stop)
    {
        char[] characters = new char[stop - start];
        for (int left = start; left < stop; left++)
        {
            characters[left - start] = _characters[top, left];
        }

        return new string(characters);
    }
}
