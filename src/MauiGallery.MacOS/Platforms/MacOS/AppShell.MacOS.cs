using Microsoft.Maui.Platforms.MacOS.Platform;

namespace MauiGallery;

/// <summary>
/// AppKit chrome for gallery windows: the backend's native source-list sidebar (an NSOutlineView, as in Finder),
/// with SF Symbols for the sections. It replaces SidebarView, which the backend can't show (see UsesNativeSidebar).
/// </summary>
public partial class AppShell
{
    private static readonly Dictionary<string, string> SectionSymbols = new()
    {
        ["home"] = "house",
        ["controls"] = "square.grid.2x2",
        ["search"] = "magnifyingglass",
        ["settings"] = "gearshape",
    };

    partial void ApplyPlatformLayout() => UpdateTitlebar();

    private void UpdateTitlebar()
    {
        // The backend's titlebar is transparent by default, so content scrolled up showed through the toolbar's Back
        // button and title. With the standard toolbar material, AppKit blurs the content underneath instead. A page
        // whose content stays below the toolbar (Search, whose results scroll under its search field) would get a
        // solid bar with a separator there, unlike every other page, so its titlebar stays transparent.
        if (Window is not { } window)
        {
            return;
        }

        var scrollsUnderTitlebar = CurrentPage is not ContentPage page || page.Content is ScrollView or ItemsView;
        if (MacOSWindow.GetTitlebarTransparent(window) == scrollsUnderTitlebar)
        {
            MacOSWindow.SetTitlebarTransparent(window, !scrollsUnderTitlebar);
        }
    }

    partial void InitializePlatformChrome()
    {
        // Read when the Shell's handler is created, so it has to be set before then.
        MacOSShell.SetUseNativeSidebar(this, true);
        Navigated += (_, _) => UpdateTitlebar();

        // The native sidebar is a translucent NSVisualEffectView, like other Mac apps' sidebars; a background color
        // would paint over it.
        ClearValue(FlyoutBackgroundColorProperty);

        foreach (var section in Items.SelectMany(item => item.Items))
        {
            if (SectionSymbols.TryGetValue(section.Route, out var symbol))
            {
                MacOSShell.SetSystemImage(section, symbol);
            }
        }
    }
}
