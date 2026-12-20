using CrosShell.State;

namespace CrosShell.Manager;

internal class ResourceManager
{
    private readonly DrawManager _draw;
    public ResourceManager(DrawManager draw)
    {
        _draw = draw;
    }
}