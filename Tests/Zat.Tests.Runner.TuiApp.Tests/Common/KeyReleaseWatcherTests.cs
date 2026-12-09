namespace Zat.Tests.Runner.TuiApp.Tests.Common;

using NUnit.Framework;

using WindowsInput.Native;

using Zat.Tests.Runner.TuiApp.Common;

[TestFixture]
public class KeyReleaseWatcherTests
{
    private readonly HashSet<VirtualKeyCode> keysDown = [];

    [Test]
    public void Poll__WhenKeyIsReleasedWhileKeyWithLowerCodeIsHeld__ThenShouldReportIt()
    {
        // Given:
        var unit = this.CreateUnit(VirtualKeyCode.SHIFT, VirtualKeyCode.F2);
        this.keysDown.UnionWith([VirtualKeyCode.SHIFT, VirtualKeyCode.F2]);
        unit.Poll();
        this.keysDown.Remove(VirtualKeyCode.F2);

        // When:
        var released = unit.Poll();

        // Then:
        Assert.That(released, Is.EqualTo([VirtualKeyCode.F2]));
    }

    [Test]
    public void Poll__WhenKeyIsStillHeld__ThenShouldNotReportIt()
    {
        // Given:
        var unit = this.CreateUnit(VirtualKeyCode.F2);
        this.keysDown.Add(VirtualKeyCode.F2);
        unit.Poll();

        // When:
        var released = unit.Poll();

        // Then:
        Assert.That(released, Is.Empty);
    }

    private KeyReleaseWatcher CreateUnit(params VirtualKeyCode[] keys)
        => new(keys, this.keysDown.Contains);
}