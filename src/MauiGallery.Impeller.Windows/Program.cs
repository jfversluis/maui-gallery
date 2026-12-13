using MauiGallery.Services;
using Microsoft.Maui.Essentials.Impeller.Windows;
using Microsoft.Maui.Platform.Impeller.Windows;

namespace MauiGallery;

/// <summary>
/// The gallery on Windows, drawn by Impeller. The test hooks (<see cref="ImpellerGalleryHooks"/>) read environment variables, e.g.
/// <c>set IMPELLER_PAGE=button</c> and <c>set IMPELLER_SNAPSHOT=C:\temp\button.png</c>. Relative paths are in the working folder.
/// </summary>
public sealed class GalleryImpellerWindowsApp : WindowsImpellerApplication
{
    protected override MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            // The Win32 host: one window drawn with OpenGL ES on ANGLE per window, and its Essentials.
            .UseMauiAppImpellerWindows(MauiProgram.CreateApp)
            .UseImpellerWindowsEssentials()
            .ConfigureGallery(new ImpellerPlatformNotes(ImpellerWindowsPlatformNotes.Notes));

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    protected override void OnStarted() => ImpellerGalleryHooks.Run(Environment.CurrentDirectory, static () => Environment.Exit(0));
}

public static class Program
{
    [STAThread]
    public static int Main(string[] args) => WindowsImpellerApplication.Run<GalleryImpellerWindowsApp>(args);
}
