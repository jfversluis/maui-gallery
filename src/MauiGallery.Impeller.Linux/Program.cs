using MauiGallery.Services;
using Microsoft.Maui.Essentials.Impeller.Linux;
using Microsoft.Maui.Platform.Impeller.Linux;

namespace MauiGallery;

/// <summary>
/// The gallery on Linux, drawn by Impeller. The test hooks (<see cref="ImpellerGalleryHooks"/>) read environment variables, e.g.
/// <c>IMPELLER_PAGE=button IMPELLER_SNAPSHOT=/tmp/button.png ./MauiGallery.Impeller.Linux</c>. Relative paths are in the working folder.
/// </summary>
public sealed class GalleryImpellerLinuxApp : LinuxImpellerApplication
{
    protected override MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            // The GTK 4 host: one window with a GtkGLArea per window, and its Essentials.
            .UseMauiAppImpellerLinux(MauiProgram.CreateApp)
            .UseImpellerLinuxEssentials()
            .ConfigureGallery(new ImpellerPlatformNotes(ImpellerLinuxPlatformNotes.Notes));

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    protected override void OnStarted() => ImpellerGalleryHooks.Run(Environment.CurrentDirectory, GtkApplication.Quit);
}

public static class Program
{
    public static void Main(string[] args) => LinuxImpellerApplication.Run<GalleryImpellerLinuxApp>(args);
}
