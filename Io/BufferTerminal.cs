namespace ExcelClone.Io;

// A terminal that keeps the screen in memory, so the browser can show it
// and the tests can read it. The keys come in with Press.
public class BufferTerminal : ITerminal
{
    public const ConsoleColor DefaultColor = ConsoleColor.Gray;

    private readonly char[,] _characters;
    private readonly ConsoleColor[,] _colors;
    private readonly Queue<ConsoleKeyInfo> _keys = new();
    private TaskCompletionSource<ConsoleKeyInfo>? _waiting;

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

    public void ResetColor() => ForegroundColor = DefaultColor;

    public Task<ConsoleKeyInfo> ReadKeyAsync()
    {
        if (_keys.Count > 0)
        {
            return Task.FromResult(_keys.Dequeue());
        }

        _waiting = new TaskCompletionSource<ConsoleKeyInfo>();
        WaitingForKey?.Invoke();
        return _waiting.Task;
    }

    // A key from the keyboard in the browser. It goes to the program if it waits for one,
    // and otherwise waits in line until the program asks.
    public void Press(ConsoleKeyInfo key)
    {
        if (_waiting is null)
        {
            _keys.Enqueue(key);
            return;
        }

        TaskCompletionSource<ConsoleKeyInfo> waiting = _waiting;
        _waiting = null;
        waiting.SetResult(key);
    }

    // The text on one line, without the spaces at the end.
    public string Line(int top) => Text(top, 0, Width).TrimEnd();

    // The parts of one line, split where the colour changes and around the cursor.
    // Spaces at the end are left out, unless the cursor is there.
    public List<TerminalSegment> Segments(int top)
    {
        int end = 0;
        for (int left = 0; left < Width; left++)
        {
            if (_characters[top, left] != ' ' || _colors[top, left] != DefaultColor)
            {
                end = left + 1;
            }
        }

        bool cursorHere = CursorVisible && CursorTop == top && CursorLeft < Width;
        if (cursorHere)
        {
            end = Math.Max(end, CursorLeft + 1);
        }

        List<TerminalSegment> segments = [];
        int start = 0;
        while (start < end)
        {
            bool isCursor = cursorHere && start == CursorLeft;
            int stop = start + 1;
            while (!isCursor
                && stop < end
                && _colors[top, stop] == _colors[top, start]
                && !(cursorHere && stop == CursorLeft))
            {
                stop++;
            }

            segments.Add(new TerminalSegment(Text(top, start, stop), _colors[top, start], isCursor));
            start = stop;
        }

        return segments;
    }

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
