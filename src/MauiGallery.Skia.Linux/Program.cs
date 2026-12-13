using MauiGallery.Services;
using Microsoft.Maui.Essentials.Skia.Linux;
using Microsoft.Maui.Platform.Skia.Linux;

namespace MauiGallery;

/// <summary>
/// The gallery on Linux, drawn by Skia. The test hooks (<see cref="SkiaGalleryHooks"/>) read environment variables, e.g.
/// <c>SKIA_PAGE=button SKIA_SNAPSHOT=/tmp/button.png ./MauiGallery.Skia.Linux</c>. Relative paths are in the working folder.
/// </summary>
public sealed class GallerySkiaLinuxApp : LinuxSkiaApplication
{
    protected override MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            // The GTK 4 host: one window with a GtkGLArea per window, and its Essentials.
            .UseMauiAppSkiaLinux(MauiProgram.CreateApp)
            .UseSkiaLinuxEssentials()
            .ConfigureGallery(new SkiaPlatformNotes(SkiaLinuxPlatformNotes.Notes));

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    protected override void OnStarted() => SkiaGalleryHooks.Run(Environment.CurrentDirectory, GtkApplication.Quit);
}

public static class Program
{
    public static void Main(string[] args) => LinuxSkiaApplication.Run<GallerySkiaLinuxApp>(args);
}
