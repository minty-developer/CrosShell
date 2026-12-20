using CrosShell.Enum;

namespace CrosShell.State;

public static class Current
{
    // ========== Application Mata Datas ==========
    public static string APP_VERSION { get; } = "v1.2.0";
    public static string APP_RESOURCE_FOLDER { get; }
        = Path.Join(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData), "CrosShell");

    // ========== Application State Datas ==========
    public static AppMode Mode {
        get;
        internal set
        {
            if(!System.Enum.IsDefined(value))
                return;

            Mode = value;
        }
    } = AppMode.Console;

    public static string AppCurrentPath {
        get;
        internal set
        {
            string FullPath = Path.GetFullPath(value, AppCurrentPath);

            if(!Directory.Exists(FullPath))
                return;

            AppCurrentPath = FullPath;
        }
    } = AppContext.BaseDirectory;
}