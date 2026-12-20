using CrosShell.State;

namespace CrosShell.Manager;

internal class CommandManager
{
    private readonly DrawManager _draw;
    private readonly ProcessManager _process;

    public CommandManager(DrawManager draw, ProcessManager process)
    {
        _draw = draw;
        _process = process;
    }

    private string GetProcessNameByCurrentOS(string windows, string linux, string macOS)
    {
        if(OperatingSystem.IsWindows())
            return windows;
        else if(OperatingSystem.IsLinux())
            return linux;
        else if(OperatingSystem.IsMacOS())
            return macOS;
        else
            return null!;
    }

    public async Task Handle(string[] input, CancellationToken ctx)
    {
        string command = input[0].ToLowerInvariant();
        switch (command)
        {
            case "help":
                _draw.DrawAppHelpScreen();
                break;

            case "echo":
                _draw.DrawResult(string.Join(' ', input[1..]));
                break;

            case "cls":
            case "clear":
                _draw.ClearScreen();
                break;

            case "calc":
            case "calculator":
                await _process.ExecuteProcessAsync(GetProcessNameByCurrentOS("calc", "gnome-calculator", "open"), OperatingSystem.IsMacOS()? ["-a", "Calculator"]: [], ctx);
                break;

            case "note":
            case "notepad":
                await _process.ExecuteProcessAsync(GetProcessNameByCurrentOS("notepad", "gnome-text-editor", "open"), OperatingSystem.IsMacOS()? ["-a", "TextEdit"]: [], ctx);
                break;

            case "env":
            case "environment":
                if(input.Length <= 1)
                {
                    _draw.DrawResult("To know about this command, type \"env [/?|--help|-h]\"");
                    return;
                }
                switch(input[1])
                {
                    case "/?":
                    case "--help":
                    case "-h":
                        _draw.DrawResult(
                        @"Usage:
                            environment [commands..]
                            env [commands..]
                        
                        Commands:
                          -- Help
                              /? | --help | -h                  Show this help message.
                          -- Current Directory
                              get-current_directory, current    Show this shells' current directory
                              set-current_directory, move       Move this shell's current direcotry
                          -- Version
                              read-version, ver                 Show this shells' version
                        
                        For more information about a command:
                            [command] /?|--help|-h"
                        );
                        break;

                    case "set-current_directory":
                    case "move":
                        if(input.Length <= 2)
                        {
                            _draw.DrawResult("To know about this command, type \"env set-current_directory [/?|--help|-h]\"");
                            break;
                        }
                        if(input[2] == "/?" || input[2] == "--help" || input[2] == "-h")
                        {
                            _draw.DrawResult(
                            @"Usage:
                                env set-current_directory [/?|--help|-h]
                                env set-current_directory [path]
                                env move [/?|--help|-h]
                                env move [path]

                            Path:
                                path you want to move to.

                            Commands:
                              --help
                                  /? | --help | -h    Show this help message.
                            
                            For more information about a command:
                                [command] /?|--help|-h"
                            );
                        }
                        break;

                    case "get-current_directory":
                    case "current":
                        _draw.DrawResult(Current.AppCurrentPath);
                        break;

                    case "read-version":
                    case "ver":
                        _draw.DrawResult(Current.APP_VERSION);
                        break;

                    default:
                        _draw.DrawResult($"Unknown Option: {input[1]}", ConsoleColor.Red);
                        break;
                }
                break;

            default:
                await _process.ExecuteProcessAsync(command, input[1..], ctx);
                break;
        }
        _draw.DrawResult();
    }

    public async Task Handle(string input, CancellationToken ctx)
        => await Handle(input.Split(' '), ctx);
}