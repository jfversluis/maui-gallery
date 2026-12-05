using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using AppKit;
using Foundation;
using Microsoft.Maui.Platforms.MacOS.Handlers;
using Microsoft.Maui.Platforms.MacOS.Platform;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's toolbar (dotnet/maui-labs, platforms/MacOS) leaves out ToolbarItems with
// Order="Secondary" altogether, and only shows a ToolbarItem's icon when it's a file or SF Symbol name, so the
// ToolbarItems sample's Rename, Duplicate and Print couldn't be reached and its Add, Share and Save showed text. Like
// .NET MAUI on Mac Catalyst, this puts the secondary items in a More menu, through the backend's own toolbar menu
// support, and draws a FontImageSource icon on the item's button. Remove this once the backend does both.
internal static class ToolbarExtras
{
    private const string TrackKey = "GalleryToolbarExtras";
    private const string ItemIdPrefix = "MauiToolbarItem_";
    private const double IconSize = 18;

    private const string SentinelId = "__MacOSToolbar_Sentinel__";

    private static readonly ConditionalWeakTable<Page, object> Tracked = [];

    // The secondary items each page's More menu was last built from.
    private static readonly ConditionalWeakTable<Page, StrongBox<string>> Signatures = [];

    public static MauiAppBuilder ShowAllToolbarItems(this MauiAppBuilder builder)
    {
        ContentPageHandler.Mapper.AppendToMapping(TrackKey, (_, page) => Track(page as Page));
        NSNotificationCenter.DefaultCenter.AddObserver(NSToolbar.NSToolbarWillAddItemNotification, OnWillAddItem);
        return builder;
    }

    private static void Track(Page? page)
    {
        if (page is null || Tracked.TryGetValue(page, out _))
        {
            return;
        }

        Tracked.Add(page, new object());
        if (page.ToolbarItems is INotifyCollectionChanged items)
        {
            items.CollectionChanged += (_, e) =>
            {
                var added = e.NewItems?.OfType<ToolbarItem>().Where(item => item.AutomationId != SentinelId).ToList() ?? [];
                var removed = e.OldItems?.OfType<ToolbarItem>().Where(item => item.AutomationId != SentinelId).ToList() ?? [];
                foreach (var item in added)
                {
                    Observe(item);
                }

                // The backend refreshes its toolbar by adding and removing an item of its own; those aren't changes.
                if (added.Count > 0 || removed.Count > 0 || e.Action == NotifyCollectionChangedAction.Reset)
                {
                    ScheduleUpdate(page);
                }
            };
        }

        foreach (var item in page.ToolbarItems)
        {
            Observe(item);
        }

        ScheduleUpdate(page);
    }

    // Once per item, without holding on to a page: the toolbar samples remove and add the same items again, and an
    // item can move to another page.
    private static void Observe(ToolbarItem item)
    {
        item.PropertyChanged -= OnItemChanged;
        item.PropertyChanged += OnItemChanged;
    }

    private static void OnItemChanged(object? sender, PropertyChangedEventArgs e)
    {
        if ((e.PropertyName is nameof(ToolbarItem.Order) or nameof(ToolbarItem.Text) or nameof(ToolbarItem.IsEnabled)) &&
            sender is ToolbarItem { Parent: Page page } && Tracked.TryGetValue(page, out _))
        {
            ScheduleUpdate(page);
        }
    }

    // The menu can't be set while the toolbar items are changing: setting it makes the backend change them too.
    private static void ScheduleUpdate(Page page) => page.Dispatcher.Dispatch(() => UpdateMoreMenu(page));

    private static void UpdateMoreMenu(Page page)
    {
        var secondary = page.ToolbarItems.Where(item => item.Order == ToolbarItemOrder.Secondary).ToList();
        var signature = string.Join('\n', secondary.Select(item => $"{item.Text}|{item.IsEnabled}"));
        if (Signatures.TryGetValue(page, out var shown) && shown.Value == signature)
        {
            return;
        }

        Signatures.AddOrUpdate(page, new StrongBox<string>(signature));

        // The backend keeps the toolbar item it made for a menu as long as the menu's identifier stays, so a changed
        // menu is removed first and added again on the next pass.
        if (MacOSToolbar.GetMenuItems(page) is not null)
        {
            MacOSToolbar.SetMenuItems(page, null);
            if (secondary.Count > 0)
            {
                Signatures.Remove(page);
                ScheduleUpdate(page);
            }

            return;
        }

        if (secondary.Count == 0)
        {
            return;
        }

        var more = new MacOSMenuToolbarItem { Text = "More", Icon = "ellipsis.circle", ShowsIndicator = false };
        foreach (var item in secondary)
        {
            var menuItem = new MacOSMenuItem { Text = item.Text ?? string.Empty, IsEnabled = item.IsEnabled };
            menuItem.Clicked += (_, _) => ((IMenuItemController)item).Activate();
            more.Items.Add(menuItem);
        }

        MacOSToolbar.SetMenuItems(page, [more]);
    }

    private static void OnWillAddItem(NSNotification notification)
    {
        if (notification.UserInfo?["item"] is not NSToolbarItem { View: NSButton button } nsItem ||
            notification.Object is not NSToolbar { Delegate: NSObject manager } toolbar ||
            !nsItem.Identifier.StartsWith(ItemIdPrefix, StringComparison.Ordinal) ||
            FindItem(toolbar, nsItem.Label) is not { IconImageSource: FontImageSource icon } item ||
            (item.Handler?.MauiContext ?? Application.Current?.Handler?.MauiContext) is not { } context ||
            CreateIcon(icon, context) is not { } image)
        {
            return;
        }

        // The backend draws the item as a text button and sets its title again whenever the item changes, so it's
        // replaced by an icon button that sends the backend's toolbar manager the same action, with the same tag.
        nsItem.View = new IconButton
        {
            BezelStyle = button.BezelStyle,
            Image = image,
            ImagePosition = NSCellImagePosition.ImageOnly,
            Tag = button.Tag,
            Enabled = button.Enabled,
            ToolTip = item.Text,
            Target = manager,
            Action = new ObjCRuntime.Selector("toolbarItemClicked:"),
        };
    }

    /// <summary>A toolbar button that shows only its icon, whatever title it's given.</summary>
    [MauiGallery.DesignSystem.Components.PlatformViewWrapper]
    private sealed class IconButton : NSButton
    {
        public override string Title
        {
            get => string.Empty;
            set { }
        }
    }

    /// <summary>The current page's toolbar item with this text, in the window the toolbar belongs to.</summary>
    // The backend doesn't say which ToolbarItem a toolbar item is for, so items are found by their text: two primary
    // items with the same text get the first one's icon.
    private static ToolbarItem? FindItem(NSToolbar? toolbar, string text)
    {
        foreach (var window in Application.Current?.Windows ?? [])
        {
            if (window.Handler?.PlatformView is NSWindow nsWindow && (toolbar is null || nsWindow.Toolbar == toolbar) &&
                CurrentPage(window.Page) is { } page &&
                page.ToolbarItems.FirstOrDefault(item => item.Text == text && item.Order != ToolbarItemOrder.Secondary) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    private static Page? CurrentPage(Page? root) => root switch
    {
        Shell shell => shell.CurrentPage,
        NavigationPage navigation => navigation.CurrentPage,
        _ => root,
    };

    // A template image, so AppKit tints it for the toolbar in each theme, like an SF Symbol.
    private static NSImage? CreateIcon(FontImageSource source, IMauiContext context)
    {
        if (string.IsNullOrEmpty(source.Glyph) || context.Services.GetService(typeof(IFontManager)) is not MacOSFontManager fonts)
        {
            return null;
        }

        var font = fonts.GetFont(Microsoft.Maui.Font.OfSize(source.FontFamily, IconSize), IconSize);
        using var text = new NSAttributedString(source.Glyph, new NSStringAttributes { Font = font, ForegroundColor = NSColor.Black });
        var size = text.Size;
        if (size.Width <= 0 || size.Height <= 0)
        {
            return null;
        }

        var image = new NSImage(size);
        image.LockFocus();
        text.DrawAtPoint(CoreGraphics.CGPoint.Empty);
        image.UnlockFocus();
        image.Template = true;
        return image;
    }
}
