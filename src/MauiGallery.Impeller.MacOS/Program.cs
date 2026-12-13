using MauiGallery.Features.Catalog;
using MauiGallery.Services;
using Microsoft.Maui.Essentials.Impeller.MacOS;
using Microsoft.Maui.Platform.Impeller;
using Microsoft.Maui.Platform.Impeller.MacOS;

namespace MauiGallery;

public sealed class GalleryImpellerMacApp : MacImpellerApplication
{
    protected override MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            // The AppKit host: one NSWindow with an MTKView that Impeller draws into per window, and the Mac's Essentials.
            .UseMauiAppImpellerMacOS(MauiProgram.CreateApp)
            .UseImpellerMacOSEssentials()
            .ConfigureGallery(new ImpellerPlatformNotes(ImpellerMacPlatformNotes.Notes));

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    /// <summary>
    /// Test hooks, as environment variables on the app's executable (as the Skia Mac head's, with IMPELLER_ for SKIA_):
    /// <list type="bullet">
    /// <item><c>IMPELLER_PAGE=button</c> opens that gallery item at launch.</item>
    /// <item><c>IMPELLER_WINDOW_SHOT=/path/to.png</c> captures the app's own window (nothing else
    /// on screen) a few seconds in.</item>
    /// <item><c>IMPELLER_TOUR=/path/to/folder</c> opens every gallery item in turn (or the comma-separated ids in
    /// <c>IMPELLER_TOUR_IDS</c>), writes each window as Impeller drew it to a PNG there, logs errors to stderr after a
    /// <c>[tour] id</c> marker, then quits.</item>
    /// </list>
    /// </summary>
    protected override void OnStarted()
    {
        var dispatcher = Dispatcher.GetForCurrentThread()!;
        if (Environment.GetEnvironmentVariable("IMPELLER_TOUR") is { Length: > 0 } tour)
        {
            dispatcher.DispatchDelayed(TimeSpan.FromSeconds(2), () => _ = TourAsync(tour));
            return;
        }

        if (Environment.GetEnvironmentVariable("IMPELLER_PAGE") is { Length: > 0 } page)
        {
            dispatcher.DispatchDelayed(TimeSpan.FromSeconds(1), () => _ = OpenAsync(page));
        }

        if (Environment.GetEnvironmentVariable("IMPELLER_WINDOW_SHOT") is { Length: > 0 } windowShot)
        {
            dispatcher.DispatchDelayed(TimeSpan.FromSeconds(4), () => _ = CaptureWindowAsync(windowShot));
        }
    }

    private static async Task<string?> OpenAsync(string itemId)
    {
        try
        {
            if (Shell.Current is not { } shell)
            {
                return "No Shell";
            }

            await shell.GoToAsync($"{Routes.AllControls}/{itemId}", animate: false);
            return null;
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }

    private async Task TourAsync(string folder)
    {
        Directory.CreateDirectory(folder);
        var ids = Environment.GetEnvironmentVariable("IMPELLER_TOUR_IDS") is { Length: > 0 } list
            ? list.Split(',')
            : Services.GetRequiredService<GalleryCatalog>().Items.Select(i => i.Id).ToArray();
        Snapshot(Path.Combine(folder, "000-home.png"));
        for (var i = 0; i < ids.Length; i++)
        {
            await Console.Error.WriteLineAsync($"[tour] {ids[i]}");
            if (await OpenAsync(ids[i]) is { } error)
            {
                await Console.Error.WriteLineAsync($"[tour] {ids[i]} failed to open: {error}");
            }

            await Task.Delay(2500);
            Snapshot(Path.Combine(folder, $"{i + 1:000}-{ids[i]}.png"));
        }

        await Console.Error.WriteLineAsync($"[tour] done: {ids.Length} pages");
        AppKit.NSApplication.SharedApplication.Terminate(AppKit.NSApplication.SharedApplication);
    }

    private void Snapshot(string file)
    {
        // Rendered off screen by Impeller and read back.
        if (Windows.FirstOrDefault()?.Handler?.PlatformView is ImpellerRoot root && root.Snapshot() is { } image)
        {
            File.WriteAllBytes(file, image.EncodePng());
        }
    }

    // Only this app's window is captured, never the rest of the screen.
    private async Task CaptureWindowAsync(string file)
    {
        var app = AppKit.NSApplication.SharedApplication;
        var window = app.MainWindow ?? app.DangerousWindows.ToArray().FirstOrDefault(w => w?.IsVisible == true);
        if (window is null || Services.GetService<Microsoft.Maui.Media.IScreenshot>() is not ScreenshotImplementation screenshots
            || await screenshots.CaptureAsync(window) is not { } shot)
        {
            await Console.Error.WriteLineAsync("Window capture failed");
            return;
        }

        await using var stream = await shot.OpenReadAsync(Microsoft.Maui.Media.ScreenshotFormat.Png);
        await using var output = File.Create(file);
        await stream.CopyToAsync(output);
        await Console.Error.WriteLineAsync($"Window captured to {file}");
    }
}

public static class Program
{
    public static void Main(string[] args) => MacImpellerApplication.Run<GalleryImpellerMacApp>(args);
}
