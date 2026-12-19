using System.Text;

namespace Minty.Shell.Dev;

public static class Program
{
    public enum STATE
    {
        BUILD,
        RUN,
    }

    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        string CurrentDirectory = AppContext.BaseDirectory;

        if(args.Length < 1) {
            Console.WriteLine("To know about this command, type \"dev [/?|--help|-h]\"");
            return;
        }

        string mode = args[1].ToLowerInvariant();

        if(mode == "/?" || mode == "--help" || mode == "-h")
        {
            Console.WriteLine("Usage:");
            Console.WriteLine("    dev [option]");
            Console.WriteLine();
            Console.WriteLine("Manage Files");
            Console.WriteLine();
            Console.WriteLine("option:");
            Console.WriteLine("    - run: run your program.");
            Console.WriteLine("    - /?, --help, -h: Show how to use this command.");
            return;
        }

        while(true)
        {
            //
        }
    }
}