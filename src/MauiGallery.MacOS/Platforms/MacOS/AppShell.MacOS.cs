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

    partial void InitializePlatformChrome()
    {
        // Read when the Shell's handler is created, so it has to be set before then.
        MacOSShell.SetUseNativeSidebar(this, true);

        foreach (var section in Items.SelectMany(item => item.Items))
        {
            if (SectionSymbols.TryGetValue(section.Route, out var symbol))
            {
                MacOSShell.SetSystemImage(section, symbol);
            }
        }

        // TODO(maui-bug): the AppKit backend shows the tab strip unless the displayed page itself sets
        // Shell.TabBarIsVisible, where .NET MAUI also looks up the page's Tab (which ApplyLayout sets). A Mac window
        // always has the sidebar, so a page that doesn't set it (or clears it, as the Shell sample does) gets the
        // hidden value instead.
        DescendantAdded += (_, e) =>
        {
            if (e.Element is Page page)
            {
                page.PropertyChanged -= KeepTabBarHidden;
                page.PropertyChanged += KeepTabBarHidden;
                HideTabBarIfUnset(page);
            }
        };
    }

    private static void KeepTabBarHidden(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == TabBarIsVisibleProperty.PropertyName && sender is Page page)
        {
            HideTabBarIfUnset(page);
        }
    }

    private static void HideTabBarIfUnset(Page page)
    {
        if (!page.IsSet(TabBarIsVisibleProperty))
        {
            SetTabBarIsVisible(page, false);
        }
    }
}
