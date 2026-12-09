namespace Zat.Tests.Runner.TuiApp.Common;

using WindowsInput.Native;

/// <summary>
/// Reports which of the watched keys were released, each watched on its own, so no other key held at the same
/// time can hide a release.
/// </summary>
internal sealed class KeyReleaseWatcher(
    IEnumerable<VirtualKeyCode> keys,
    KeyReleaseWatcher.KeyPressResolver isKeyDown)
{
    private readonly VirtualKeyCode[] keys = [.. keys.Distinct()];
    private readonly HashSet<VirtualKeyCode> keysDown = [];

    /// <summary>Tells whether the key is currently held down.</summary>
    public delegate bool KeyPressResolver(VirtualKeyCode key);

    /// <returns>The watched keys that went from down to up since the previous poll.</returns>
    public VirtualKeyCode[] Poll()
    {
        var released = new List<VirtualKeyCode>();
        foreach (var key in this.keys)
        {
            if (isKeyDown(key))
            {
                this.keysDown.Add(key);
            }
            else if (this.keysDown.Remove(key))
            {
                released.Add(key);
            }
        }

        return [.. released];
    }
}