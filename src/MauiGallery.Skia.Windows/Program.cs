using MauiGallery.Services;
using Microsoft.Maui.Essentials.Skia.Windows;
using Microsoft.Maui.Platform.Skia.Windows;

namespace MauiGallery;

/// <summary>
/// The gallery on Windows, drawn by Skia. The test hooks (<see cref="SkiaGalleryHooks"/>) read environment variables, e.g.
/// <c>set SKIA_PAGE=button</c> and <c>set SKIA_SNAPSHOT=C:\temp\button.png</c>. Relative paths are in the working folder.
/// </summary>
public sealed class GallerySkiaWindowsApp : WindowsSkiaApplication
{
    protected override MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            // The Win32 host: one window drawn with Direct3D 12 per window, and its Essentials.
            .UseMauiAppSkiaWindows(MauiProgram.CreateApp)
            .UseSkiaWindowsEssentials()
            .ConfigureGallery(new SkiaPlatformNotes(SkiaWindowsPlatformNotes.Notes));

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    protected override void OnStarted() => SkiaGalleryHooks.Run(Environment.CurrentDirectory, static () => Environment.Exit(0));
}

public static class Program
{
    [STAThread]
    public static int Main(string[] args) => WindowsSkiaApplication.Run<GallerySkiaWindowsApp>(args);
}
