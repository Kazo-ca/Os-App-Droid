using Kazo.Os.App.Abstractions;

namespace Kazo.Droid;

/// <summary>
/// The manifest of Kazo Droid (<c>ca.kazo.droid</c>, decision A7 of the Android plan): an app that
/// runs Android (LineageOS, from the wasmdroid project) inside Kazo OS, in a virtual machine of
/// Os-x86 (<c>ca.kazo.x86</c>, unkernel engine, Os-x86 ADR 0001). The build generates
/// <c>manifest.json</c> from this class (Kazo.Os.App.Build); it is never instantiated at run time.
/// <para>
/// This placeholder (work item 6) does not declare its dependency on Os-x86 yet: Os-x86 is not in
/// the Kazo OS Store, so a mandatory dependency would make the development host and the CI's short
/// test on the trimmed Kazo OS refuse the app (Kazo ADR 0248). Work item 8, which calls Ix86, adds
/// the mandatory dependency, the Os-x86 submodule and a development host with the Feature, as
/// BoxedWine does.
/// </para>
/// </summary>
[AppManifest]
public sealed class DroidApp : AppDefinition
{
    /// <summary>The identifier of the app (decision A7).</summary>
    public const string AppId = "ca.kazo.droid";

    /// <inheritdoc />
    public override string Id => AppId;

    /// <inheritdoc />
    public override string Name => "Kazo Droid";

    /// <summary>
    /// The app's version. A tag v&lt;version&gt; publishes it to the Kazo OS Store
    /// (.github/workflows/publish-to-kazoos-store.yml): change it here, then tag.
    /// </summary>
    public override string Version => "0.1.0";

    /// <inheritdoc />
    public override AppKind Kind => AppKind.Window;

    /// <inheritdoc />
    public override Type EntryPoint => typeof(MainWindow);

    /// <inheritdoc />
    public override string PublisherId => "pub.kazo";

    /// <inheritdoc />
    public override string Description => "Runs Android apps inside Kazo OS, in a virtual machine of Os-x86.";

    /// <inheritdoc />
    public override string Category => "emulation";

    /// <summary>No capability yet: work item 8 adds the ones the window needs (files, the Os-x86 service).</summary>
    public override IReadOnlyList<string> Capabilities => [];
}
