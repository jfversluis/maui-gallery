using MauiGallery.Services;
using Microsoft.Maui.Platform.Skia.iOS;

namespace MauiGallery;

/// <summary>
/// The gallery on iOS, drawn by Skia. The test hooks (<see cref="SkiaGalleryHooks"/>) read environment variables, which
/// the simulator passes on with the SIMCTL_CHILD_ prefix, e.g.
/// <c>SIMCTL_CHILD_SKIA_PAGE=button SIMCTL_CHILD_SKIA_SNAPSHOT=/tmp/button.png xcrun simctl launch booted com.jfversluis.mauigallery.skia</c>.
/// Relative paths are in the app's data folder.
/// </summary>
public sealed class GallerySkiaIosApp : IosSkiaApplication
{
    protected override MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            // The UIKit host: one UIWindowScene with a Metal surface per window. Essentials are .NET MAUI's own iOS ones.
            .UseMauiAppSkiaIos(MauiProgram.CreateApp)
            .ConfigureGallery(new SkiaPlatformNotes(SkiaIosPlatformNotes.Notes, SkiaIosPlatformNotes.LeftOut));

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    protected override void OnStarted() => SkiaGalleryHooks.Run(FileSystem.AppDataDirectory, static () => Environment.Exit(0));
}

public static class Program
{
    public static void Main(string[] args) => IosSkiaApplication.Run<GallerySkiaIosApp>(args);
}
