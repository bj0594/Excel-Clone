using System.Text;
using ExcelClone.Io;

namespace ExcelClone;

// Entry point for the Excel Clone application in the terminal.
// The program itself is in ExcelCloneApp, so the browser can run the same code.
internal static class Program
{
    private static async Task Main()
    {
        Console.OutputEncoding =
            Encoding.UTF8;

        Terminal.Current = new SystemTerminal();

        await ExcelCloneApp.RunAsync();
    }
}
