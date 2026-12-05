using AppKit;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend (dotnet/maui-labs, platforms/MacOS) builds a view's ContextFlyout into an NSMenu
// once, when it's mapped. That menu runs an item's Command but doesn't raise Clicked, leaves out icons, submenus and
// shortcuts, lets AppKit enable every item, and never sees later changes (such as the item card's Add to Favorites /
// Remove from Favorites). This menu is built from the MenuFlyout each time it opens instead. The backend maps
// ContextFlyout on the shared view mapper from each handler's static constructor, which would replace a mapping added
// there, so it's added to the mappers of the views the gallery gives context menus. Remove this once the backend's
// context menus match .NET MAUI's.
internal static class ContextMenus
{
    private const string ContextFlyout = "ContextFlyout";

    public static MauiAppBuilder BuildContextMenus(this MauiAppBuilder builder)
    {
        BorderHandler.Mapper.ReplaceMapping<IBorderView, BorderHandler>(ContextFlyout, (handler, view) => Map(handler.PlatformView, view));
        LayoutHandler.Mapper.ReplaceMapping<Microsoft.Maui.ILayout, LayoutHandler>(ContextFlyout, (handler, view) => Map(handler.PlatformView, view));
        ContentViewHandler.Mapper.ReplaceMapping<IContentView, ContentViewHandler>(ContextFlyout, (handler, view) => Map(handler.PlatformView, view));
        LabelHandler.Mapper.ReplaceMapping<ILabel, LabelHandler>(ContextFlyout, (handler, view) => Map(handler.PlatformView, view));
        ImageHandler.Mapper.ReplaceMapping<Microsoft.Maui.IImage, ImageHandler>(ContextFlyout, (handler, view) => Map(handler.PlatformView, view));
        ButtonHandler.Mapper.ReplaceMapping<IButton, ButtonHandler>(ContextFlyout, (handler, view) => Map(handler.PlatformView, view));
        return builder;
    }

    private static void Map(NSView? platformView, IView view)
    {
        if (platformView is not null && view is View mauiView)
        {
            platformView.Menu = FlyoutBase.GetContextFlyout(mauiView) is MenuFlyout flyout ? new FlyoutMenu(flyout) : null;
        }
    }

    /// <summary>A context menu that rebuilds its items from the MenuFlyout whenever it's about to open.</summary>
    private sealed class FlyoutMenu : NSMenu
    {
        // NSMenu holds its delegate weakly; this field keeps it alive with the menu.
        private readonly Updater _updater;

        public FlyoutMenu(MenuFlyout flyout)
        {
            _updater = new Updater(flyout);
            Delegate = _updater;
        }

        private sealed class Updater(MenuFlyout flyout) : NSMenuDelegate
        {
            public override void NeedsUpdate(NSMenu menu)
            {
                menu.RemoveAllItems();
                NativeMenuBuilder.AddItems(menu, flyout);
            }

            public override void MenuWillHighlightItem(NSMenu menu, NSMenuItem item)
            {
            }
        }
    }
}
