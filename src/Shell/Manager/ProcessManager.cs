using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace CrosShell.Manager;

internal class ProcessManager: IDisposable
{
    // -- Drawer
    private readonly DrawManager _draw;

    // -- Encoding
    private readonly Encoding InputEncoding;
    private readonly Encoding OutputEncoding;

    public ProcessManager(DrawManager draw)
    {
        _draw = draw;

        // Encoding 설정
        InputEncoding = Console.InputEncoding;
        OutputEncoding = Console.OutputEncoding;

        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
    }

    public void Dispose()
    {
        Console.OutputEncoding = OutputEncoding;
        Console.InputEncoding = InputEncoding;
    }

    public async Task<int> ExecuteProcessAsync(string fileName, IEnumerable<string> arguments, CancellationToken ctx)
    {
        // 프로세스
        using Process process = new();

        // 프로세스 설정
        process.StartInfo = new ProcessStartInfo (fileName, arguments)
        {
            UseShellExecute = false,
            CreateNoWindow = true,

            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = false,

            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        try
        {
            // 시작
            process.Start();

            Task outputTask = RedirectOutputAsync(reader: process.StandardOutput, writer: Console.Out, ctx);
            Task errorTask = RedirectOutputAsync(reader: process.StandardError, writer: Console.Error, ctx);

            // 출력 모두 읽기
            await Task.WhenAll(outputTask, errorTask, process.WaitForExitAsync());

            return process.ExitCode;
        }
        catch (OperationCanceledException) // 토큰에 의한 중지
        {
            return -1;
        }
        catch (Win32Exception ex)
        {
            int errorCode = ex.NativeErrorCode;

            // 에러 메시지 판별
            if (errorCode == 2)
            {
                _draw.DrawResult(message: $"Unknown command: {fileName}", textColor: ConsoleColor.Red);
            }
            else if (OperatingSystem.IsWindows() && errorCode == 5
                || !OperatingSystem.IsWindows() && (errorCode == 1 || errorCode == 13))
            {
                _draw.DrawResult( message: $"Access denied: {fileName}", textColor: ConsoleColor.Red);
            }
            else
            {
                Console.Error.WriteLine($"Unknown error in {fileName}: {ex.Message}");
            }

            return -1;
        }
    }

    // 출력을 읽는 함수
    public async Task RedirectOutputAsync(StreamReader reader, TextWriter writer, CancellationToken ctx)
    {
        try
        {
            while (await reader.ReadLineAsync(ctx) is { } line)
            {
                await writer.WriteLineAsync(value: line);
            }
        } catch (OperationCanceledException)
        {
            return;
        }
    }
}