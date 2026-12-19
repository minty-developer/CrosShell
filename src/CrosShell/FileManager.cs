namespace Minty.Shell.FileManager;

public static class FM
{
    public static string CurrentDirectory {
        get;
        set
        {
            string targetPath = Path.GetFullPath(Path.Join(CurrentDirectory, value));
            if(!Directory.Exists(targetPath))
                return;

            CurrentDirectory = targetPath;
            Environment.CurrentDirectory = targetPath;
        }
    } = AppContext.BaseDirectory;

    public static bool IsCurrentDirectorySetValid(string path)
        => Directory.Exists(Path.GetFullPath(Path.Join(CurrentDirectory, path)));
}