using Kazo.Os.App.Abstractions;

namespace Kazo.Droid.Tests;

/// <summary>The app's manifest class, the source of the generated manifest.json.</summary>
public sealed class ManifestTests
{
    private readonly DroidApp _app = new();

    [Fact]
    public void The_app_is_a_window_app_with_its_id()
    {
        Assert.Equal("ca.kazo.droid", _app.Id);
        Assert.Equal("Kazo Droid", _app.Name);
        Assert.Equal("pub.kazo", _app.PublisherId);
        Assert.Equal(AppKind.Window, _app.Kind);
        Assert.Equal(typeof(MainWindow), _app.EntryPoint);
    }

    [Fact]
    public void The_placeholder_declares_no_dependency_yet()
    {
        // Work item 8 adds the mandatory dependency on Os-x86 (ca.kazo.x86) with its first call to Ix86.
        Assert.Empty(_app.Dependencies);
    }

    [Fact]
    public void The_placeholder_asks_for_no_capability()
    {
        Assert.Empty(_app.Capabilities);
    }
}
