using MauiGallery.Features.Catalog;
using Microsoft.Maui.Platform.Impeller;

namespace MauiGallery;

/// <summary>
/// Test hooks for the Impeller device heads (iOS, Android, Windows, Linux), read from environment variables once the app has
/// started. They are how the heads are checked without a person at the screen:
/// <list type="bullet">
/// <item><c>IMPELLER_PAGE=button</c> opens that gallery item (its id) at launch.</item>
/// <item><c>IMPELLER_SNAPSHOT=shot.png</c> writes the window, as Impeller drew it off screen, to a PNG a few seconds in.</item>
/// <item><c>IMPELLER_TOUR=folder</c> opens every gallery item in turn (or the comma-separated ids in <c>IMPELLER_TOUR_IDS</c>),
/// writes each window to a PNG there, logs errors after a <c>[tour] id</c> marker, then quits.</item>
/// </list>
/// Relative paths are resolved against the folder the head passes (the app's files folder on Android and iOS).
/// </summary>
public static class ImpellerGalleryHooks
{
    public static void Run(string baseFolder, Action quit)
    {
        var dispatcher = Dispatcher.GetForCurrentThread()!;
        if (Read("IMPELLER_TOUR") is { } tour)
        {
            dispatcher.DispatchDelayed(TimeSpan.FromSeconds(2), () => _ = TourAsync(Path.Combine(baseFolder, tour), quit));
            return;
        }

        var page = Read("IMPELLER_PAGE");
        if (page is not null)
        {
            dispatcher.DispatchDelayed(TimeSpan.FromSeconds(1), () => _ = OpenAsync(page));
        }

        if (Read("IMPELLER_SNAPSHOT") is { } snapshot)
        {
            var delay = TimeSpan.FromSeconds(page is null ? 3 : 5);
            dispatcher.DispatchDelayed(delay, () => Snapshot(Path.Combine(baseFolder, snapshot)));
        }
    }

    private static string? Read(string name) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } value ? value : null;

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

    private static async Task TourAsync(string folder, Action quit)
    {
        Directory.CreateDirectory(folder);
        var ids = Read("IMPELLER_TOUR_IDS") is { } list
            ? list.Split(',')
            : IPlatformApplication.Current!.Services.GetRequiredService<GalleryCatalog>().Items.Select(i => i.Id).ToArray();
        Snapshot(Path.Combine(folder, "000-home.png"));
        for (var i = 0; i < ids.Length; i++)
        {
            Console.WriteLine($"[tour] {ids[i]}");
            if (await OpenAsync(ids[i]) is { } error)
            {
                Console.WriteLine($"[tour] {ids[i]} failed to open: {error}");
            }

            await Task.Delay(2500);
            Snapshot(Path.Combine(folder, $"{i + 1:000}-{ids[i]}.png"));
        }

        Console.WriteLine($"[tour] done: {ids.Length} pages");
        quit();
    }

    private static void Snapshot(string file)
    {
        // Rendered off screen by Impeller and read back.
        if (Application.Current?.Windows is not [{ Handler.PlatformView: ImpellerRoot root }, ..]
            || root.Snapshot() is not { } image)
        {
            Console.WriteLine("[hooks] No window to snapshot");
            return;
        }

        File.WriteAllBytes(file, image.EncodePng());
        Console.WriteLine($"[hooks] Snapshot written to {file}");
    }
}
