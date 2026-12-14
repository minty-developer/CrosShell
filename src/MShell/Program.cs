using System.Text;

using System.Diagnostics;

using Minty.Shell.FileManager;
using Minty.Shell.ProcessManager;
using Minty.Shell.UIManager;

namespace Minty.Shell;

public static class Program
{
    /// <summary> 어플리케이션의 버전 </summary>
    private static readonly string VERSION = "v1.2.0";

    /// <summary>
    /// 메인 함수
    /// </summary>
    /// <param name="args">외부 프로그램으로부터 받을 인자 (아직 미구현)</param>
    /// <returns>작업 Task</returns>
    public static async Task Main(string[] args)
    {
        // 복구를 위한 저장
        Encoding Output = Console.OutputEncoding;
        Encoding Input = Console.InputEncoding;

        // 자식 프로세스와의 입출력 설정
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            // [Ctrl] + [C] 대처용
            using CancellationTokenSource ctx = new();

            // 화면 그리기
            Console.Clear();
            DrawMainContent();

            // 키 연결
            Console.CancelKeyPress += (_, e) => { e.Cancel = true; ctx.Cancel(); };

            while(true)
            {
                // [1] 기본 화면 출력
                UIM.WriteLine(message: $"{Path.GetFullPath(FM.CurrentDirectory)}");
                UIM.Write(message: ">> ", textColor: ConsoleColor.Blue);
                string? command = Console.ReadLine();
                Console.WriteLine();

                // [2] 공백은 넘기기
                if(string.IsNullOrWhiteSpace(value: command)) { continue; }

                // [3] 명령어별 분기 처리
                string[] commands = command.Split(separator: ' ', options: StringSplitOptions.RemoveEmptyEntries);
                switch(commands[0].ToLowerInvariant())
                {
                    // 종료
                    case "quit":
                    case "exit":
                        return;

                    // 도움말
                    case "help":
                        DrawHelpContent();
                        break;

                    // 에코
                    case "echo":
                        UIM.WriteLine(string.Join(" ", commands[1..]));
                        break;

                    // 커멘드 창 클리어
                    case "cls":
                    case "clear":
                        Console.Clear();
                        DrawMainContent();
                        break;

                    // 계산기
                    case "calc":
                    case "calculator":
                        if(OperatingSystem.IsWindows())
                            Process.Start(fileName: "calc");
                        else if(OperatingSystem.IsLinux())
                            Process.Start(fileName: "gnome-calculator");
                        else if(OperatingSystem.IsMacOS())
                            Process.Start(fileName: "open", arguments: "-a Calculator");
                        break;

                    // 기본 텍스트 편집기
                    case "note":
                    case "notepad":
                        if(OperatingSystem.IsWindows())
                            Process.Start(fileName: "notepad");
                        else if(OperatingSystem.IsLinux())
                            Process.Start(fileName: "gnome-text-editor");
                        else if(OperatingSystem.IsMacOS())
                            Process.Start(fileName: "open", arguments: "-a TextEdit");
                        break;

                    // 쉘 자체의 환경을 확인
                    case "environment":
                    case "env":
                        ProcessEnv(commands);
                        break;

                    // 확장 명령어 실행
                    default:
                        await PM.ExecuteProcessAsync(fileName: Path.Join(AppContext.BaseDirectory, $"{commands[0]}.exe"), arguments: [FM.CurrentDirectory, .. commands[1..]], ctx: ctx.Token);
                        Console.WriteLine();
                        break;
                }
            }
        } catch(OperationCanceledException) // [Ctrl] + [C]에 의한 종료
        {
            UIM.WriteLine(message: "Shell Exited.", textColor: ConsoleColor.Yellow);
            return;
        } catch (Exception ex) // 내부에서 터진 에러
        {
            UIM.WriteLine(exception: ex, textColor: ConsoleColor.Red);
        } finally // 최종적으로 색 정리
        {
            Console.ResetColor();
            Console.OutputEncoding = Output;
            Console.InputEncoding = Input;
        }

        // 최종 종료 (명시)
        return;
    }

    /// <summary> 메인 화면을 그리는 함수 </summary>
    private static void DrawMainContent()
    {
        UIM.WriteLine(message: $">_ Minty Shell {VERSION}", textColor: ConsoleColor.Blue);
        UIM.WriteLine(message: $"     (c) Minty Shell. All rights reserved", textColor: ConsoleColor.DarkGray);
        UIM.WriteLine();
    }

    /// <summary> 메인 도움말을 그리는 함수 </summary>
    private static void DrawHelpContent()
    {
        UIM.WriteLine(message: $">_ Minty Shell {VERSION}");
        UIM.WriteLine(message: "    (c) Minty Shell. All rights reserved");
        UIM.WriteLine();
        UIM.WriteLine(message: "Usage:");
        UIM.WriteLine(message: "    [command] [arguments...]");
        UIM.WriteLine();
        UIM.WriteLine(message: "Commands:");
        UIM.WriteLine();
        UIM.WriteLine(message: "    help                 Show this help message.");
        UIM.WriteLine(message: "    quit, exit           Exit Minty Shell.");
        UIM.WriteLine(message: "    echo                 Print a message.");
        UIM.WriteLine(message: "    cls, clear            Clear the screen.");
        UIM.WriteLine(message: "    calc, calculator      Open Calculator.");
        UIM.WriteLine(message: "    note, notepad         Open Notepad.");
        UIM.WriteLine();
        // TODO: 폴더 내에 있는 배열을 순회하며 무슨 함수가 있는지 확인 로직 필요
        // UIM.WriteLine(message: "    file                  Manage files.");
        // UIM.WriteLine(message: "    process               Manage processes.");
        UIM.WriteLine(message: "    environment, env      Manage Shell environment.");
        UIM.WriteLine();
        UIM.WriteLine(message: "For more information about a command:");
        UIM.WriteLine(message: "    [command] /?");
    }

    /// <summary>
    /// 환경 명령어를 처리하는 함수
    /// </summary>
    /// <param name="args">인자 배열</param>
    private static void ProcessEnv(string[] args)
    {
        if(args.Length == 1)
        {
            UIM.WriteLine(message: "To know about this command, type \"env [/?|--help|-h]\"");
            return;
        }
        switch (args[1])
        {
            case "/?":
            case "--help":
            case "-h":
                Console.WriteLine("env [mode] [options...]");
                Console.WriteLine();
                Console.WriteLine("Control Files");
                Console.WriteLine();
                Console.WriteLine("mode:");
                Console.WriteLine("    - move, currentDirectory-move: Move this shells' current directory");
                Console.WriteLine("    - show, currentDirectory-show: Move this shells' current directory");
                Console.WriteLine("    - /?, --help, -h: Show how to use this command.");
                break;
            case "set-current_directory":
            case "move":
                if(args.Length == 2)
                {
                    UIM.WriteLine(message: "To know about this command, type \"env move [/?|--help|-h]\"");
                    break;
                }
                if(args[2] == "/?" || args[2] == "--help" || args[2] == "-h")
                {
                    UIM.WriteLine(message: "env move [option]\nmove [path]\n\nMove current directory\n\noption:\n    - /?, --help, -h: Show how to use this command");
                    break;
                }
                if(!FM.IsCurrentDirectorySetValid(args[2]))
                {
                    UIM.WriteLine(message: "Moving is not allowed. Is Directory Exsist?", textColor: ConsoleColor.Yellow);
                }
                FM.CurrentDirectory = args[2];
                break;
            case "get-current_directory":
            case "current":
                UIM.WriteLine(message: FM.CurrentDirectory);
                break;
            case "read-version":
            case "ver":
                UIM.WriteLine(message: VERSION);
                break;
            default:
                UIM.WriteLine(message: $"Unknown Option: {args[1]}", textColor: ConsoleColor.Red);
                break;
        }
    }
}