using MauiGallery.DesignSystem.Components;
using ImpellerEntryHandler = Microsoft.Maui.Platform.Impeller.Handlers.EntryHandler;

namespace MauiGallery;

/// <summary>
/// The Impeller backend's part of <see cref="BorderlessEntry"/>, which strips each platform's field chrome in its own #if
/// branch (DesignSystem/Components/BorderlessEntry.cs): here, the frame the drawn field paints around itself. The
/// surrounding frame (the search box) draws the chrome.
/// </summary>
internal static class BorderlessEntryImpeller
{
    public static MauiAppBuilder ConfigureBorderlessEntry(this MauiAppBuilder builder)
    {
        ImpellerEntryHandler.Mapper.AppendToMapping(nameof(BorderlessEntry), (handler, view) =>
        {
            if (view is BorderlessEntry)
            {
                handler.PlatformView.ShowFrame = false;
            }
        });
        return builder;
    }
}
