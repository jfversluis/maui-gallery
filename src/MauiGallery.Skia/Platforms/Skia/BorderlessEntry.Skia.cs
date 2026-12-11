using MauiGallery.DesignSystem.Components;
using SkiaEntryHandler = Microsoft.Maui.Platform.Skia.Handlers.EntryHandler;

namespace MauiGallery;

/// <summary>
/// The Skia backend's part of <see cref="BorderlessEntry"/>, which strips each platform's field chrome in its own #if
/// branch (DesignSystem/Components/BorderlessEntry.cs): here, the frame the drawn field paints around itself. The
/// surrounding frame (the search box) draws the chrome.
/// </summary>
internal static class BorderlessEntrySkia
{
    public static MauiAppBuilder ConfigureBorderlessEntry(this MauiAppBuilder builder)
    {
        SkiaEntryHandler.Mapper.AppendToMapping(nameof(BorderlessEntry), (handler, view) =>
        {
            if (view is BorderlessEntry)
            {
                handler.PlatformView.ShowFrame = false;
            }
        });
        return builder;
    }
}
