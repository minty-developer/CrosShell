using CrosShell.State;

namespace CrosShell.Manager;

internal class DrawManager: IDisposable
{
    // ========== Constructor ==========
    public DrawManager()
    {
        Console.Clear();
    }

    // ========== Dispose ==========
    public void Dispose()
    {
        Console.ResetColor();
        Console.Clear();
    }

    // ========== Helper Method ==========
    private static void WriteLine(string message = "", Exception? exception = null, ConsoleColor textColor = ConsoleColor.White)
    {
        try
        {
            Console.ForegroundColor = textColor;
            if(!message.IsWhiteSpace())
                Console.WriteLine(message);
            if(exception is not null)
                Console.WriteLine(exception);
        } catch {}
        finally
        {
            Console.ResetColor();
        }
    }

    private static void NewLine()
        => Console.WriteLine();

    private static void Write(string message = "", ConsoleColor textColor = ConsoleColor.White)
    {
        Console.ForegroundColor = textColor;
        Console.Write(message);
        Console.ResetColor();
    }

    // ========== Main Entry ==========

    // -- Draw
    public void DrawMainScreen()
    {
        WriteLine(message: $">_ CrosShell {Current.APP_VERSION}", textColor: ConsoleColor.Blue);
        WriteLine(message: $"     (c) CrosShell. All rights reserved", textColor: ConsoleColor.DarkGray);
        NewLine();
    }

    public void DrawAppHelpScreen()
    {
        WriteLine(message: $">_ CrosShell {Current.APP_VERSION}");
        WriteLine(message: "    (c) CrosShell. All rights reserved");
        NewLine();
        WriteLine(message: "Usage:");
        WriteLine(message: "    [command] [arguments...]");
        NewLine();
        WriteLine(message: "Commands:");
        WriteLine(message: "  -- System");
        WriteLine(message: "      help                 Show this help message.");
        WriteLine(message: "      quit, exit           Exit Minty Shell.");
        WriteLine(message: "      echo                 Print a message.");
        WriteLine(message: "      cls, clear            Clear the screen.");
        WriteLine(message: "      environment, env      Manage Shell environment.");
        WriteLine(message: "  -- Programs");
        WriteLine(message: "      calc, calculator      Open Calculator.");
        WriteLine(message: "      note, notepad         Open Notepad.");
        NewLine();
        WriteLine(message: "For more information about a command:");
        WriteLine(message: "    [command] /?");
    }

    public void DrawResult()
        => NewLine();

    public void DrawResult(string message)
        => WriteLine(message: message);

    public void DrawResult(string message, ConsoleColor textColor)
        => WriteLine(message: message, textColor: textColor);

    public void DrawResult(Exception exception)
        => WriteLine(exception: exception, textColor: ConsoleColor.Red);

    public void DrawResult(Exception exception, ConsoleColor textColor)
        => WriteLine(exception: exception, textColor: textColor);

    // -- Input
    public string GetInput() {
        WriteLine(message: Current.AppCurrentPath);
        string result = Console.ReadLine() ?? "";
        NewLine();
        return result;
    }

    // -- Clear
    public void ClearScreen()
    {
        Console.Clear();
        DrawMainScreen();
    }
}