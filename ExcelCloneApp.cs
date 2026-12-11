using ExcelClone.Input;
using ExcelClone.Io;
using ExcelClone.Models;

namespace ExcelClone;

// The program: the welcome, a new table, editing it, and the question about another one.
// It only uses Terminal, so the same code runs in the terminal and in the browser.
internal static class ExcelCloneApp
{
    public static async Task RunAsync()
    {
        Terminal.CursorVisible = false;

        while (true)
        {
            Terminal.Clear();

            await ShowWelcomeAsync();

            TableSize tableSize =
                await TableSetup.CreateAsync();

            if (tableSize.Cancelled)
            {
                Terminal.CursorVisible = true;
                return;
            }

            Table table =
                new Table(
                    tableSize.DataRows,
                    tableSize.Columns);

            await TableEditor.RunAsync(table);

            Terminal.Clear();

            Terminal.WriteLine(
                "Table closed.");

            Terminal.WriteLine();

            Terminal.Write(
                "Create another table? (Y/N): ");

            ConsoleKey key =
                (await Terminal.ReadKeyAsync()).Key;

            if (key != ConsoleKey.Y)
            {
                Terminal.CursorVisible = true;
                return;
            }
        }
    }

    private static async Task ShowWelcomeAsync()
    {
        Terminal.WriteLine(
            "============================================");

        Terminal.WriteLine(
            "                 EXCEL CLONE");

        Terminal.WriteLine(
            "============================================");

        Terminal.WriteLine();

        Terminal.WriteLine(
            "A small terminal-based spreadsheet.");

        Terminal.WriteLine();

        Terminal.WriteLine(
            "Press any key to continue...");

        await Terminal.ReadKeyAsync();
    }
}
