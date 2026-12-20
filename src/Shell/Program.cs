using CrosShell.Enum;
using CrosShell.Manager;
using CrosShell.State;

namespace CrosShell;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        // 클래스 불러 오기
        using DrawManager Drawer = new();
        using ProcessManager Processor = new(Drawer);
        ResourceManager Resourcer = new(Drawer);
        CommandManager Commander = new(Drawer, Processor);

        // 모드 분류
        if(args.Length > 1)
            Current.Mode = AppMode.DLL;
        else
            Current.Mode = AppMode.Console;

        // 모드
        switch (Current.Mode)
        {
            // 콘솔
            case AppMode.Console:
                using (CancellationTokenSource ctx = new()) {

                    // [1] Ctrl + C 연결
                    void handler(object? _, ConsoleCancelEventArgs e)
                    {
                        e.Cancel = true;
                        ctx.Cancel();
                    }
                    Console.CancelKeyPress += handler;

                    try
                    {
                        // [2] 기본 화면 출력
                            Drawer.DrawMainScreen();

                        // 메인 루프
                        while(true)
                        {
                            // [3] 기본 입력 받기
                            string inputed = Drawer.GetInput();

                            // [4] 공백은 넘기기
                            if(string.IsNullOrWhiteSpace(inputed))
                                continue;

                            // [5] Quit이면 종료
                            if(inputed.TrimEnd() == "quit" || inputed.TrimEnd() == "exit")
                            {
                                Drawer.DrawResult("Shell Exited as 0.");
                                break;
                            }

                            // [6] 명령어 처리
                            await Commander.Handle(inputed, ctx.Token);
                        }

                        // [7] 종료
                        return 0;
                    }
                    // Ctrl + C 키에 의한 종료
                    catch (OperationCanceledException)
                    {
                        Drawer.DrawResult("Shell Exited as 0.");
                        return 0;
                    }
                    // 실행 중 발생한 오류
                    catch (Exception ex)
                    {
                        Drawer.DrawResult(ex);
                        return 1;
                    }
                    // 최종 종료
                    finally
                    {
                        // Ctrl + C에서 해제
                        Console.CancelKeyPress -= handler;
                    }
                }

            // DLL
            case AppMode.DLL:
                try
                {
                    // [1] 명령어 처리
                    await Commander.Handle(args, default);
                }
                // 실행 중 발생한 오류
                catch (Exception ex)
                {
                    Drawer.DrawResult(ex);
                    return 1;
                }

                // [2] 종료
                return 0;

            // 예외
            default:
                Drawer.DrawResult("Unknown Mode.", ConsoleColor.Red);
                return 1;
        }
    }
}