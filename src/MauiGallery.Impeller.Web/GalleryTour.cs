using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using MauiGallery.Features.Catalog;

namespace MauiGallery;

/// <summary>
/// Test hooks for checking every page in a browser (scripted with Playwright or from the console):
/// <c>await galleryTour.ids()</c> lists the gallery items, <c>await galleryTour.open("button")</c> opens one and resolves
/// with an empty string, or the error that opening it threw. main.js puts them on <c>globalThis.galleryTour</c>.
/// </summary>
[SupportedOSPlatform("browser")]
public static partial class GalleryTour
{
    [JSExport]
    public static string Ids() =>
        string.Join(',', IPlatformApplication.Current!.Services.GetRequiredService<GalleryCatalog>().Items.Select(i => i.Id));

    [JSExport]
    public static async Task<string> Open(string itemId)
    {
        try
        {
            if (Shell.Current is not { } shell)
            {
                return "No Shell";
            }

            await shell.GoToAsync($"{Routes.AllControls}/{itemId}", animate: false);
            return "";
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }
}
