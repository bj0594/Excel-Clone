namespace ExcelClone.Io;

// A piece of one line with the same colour. IsCursor marks the cell where the cursor is.
public record TerminalSegment(string Text, ConsoleColor Color, bool IsCursor);
