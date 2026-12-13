using MauiGallery.Services;
using Microsoft.Maui.Platform.Impeller.iOS;

namespace MauiGallery;

/// <summary>
/// The gallery on iOS, drawn by Impeller. The test hooks (<see cref="ImpellerGalleryHooks"/>) read environment variables, which
/// the simulator passes on with the SIMCTL_CHILD_ prefix, e.g.
/// <c>SIMCTL_CHILD_IMPELLER_PAGE=button SIMCTL_CHILD_IMPELLER_SNAPSHOT=/tmp/button.png xcrun simctl launch booted com.jfversluis.mauigallery.impeller</c>.
/// Relative paths are in the app's data folder.
/// </summary>
public sealed class GalleryImpellerIosApp : IosImpellerApplication
{
    protected override MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            // The UIKit host: one UIWindowScene with a Metal surface per window. Essentials are .NET MAUI's own iOS ones.
            .UseMauiAppImpellerIos(MauiProgram.CreateApp)
            .ConfigureGallery(new ImpellerPlatformNotes(ImpellerIosPlatformNotes.Notes, ImpellerIosPlatformNotes.LeftOut));

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    protected override void OnStarted() => ImpellerGalleryHooks.Run(FileSystem.AppDataDirectory, static () => Environment.Exit(0));
}

public static class Program
{
    public static void Main(string[] args) => IosImpellerApplication.Run<GalleryImpellerIosApp>(args);
}
