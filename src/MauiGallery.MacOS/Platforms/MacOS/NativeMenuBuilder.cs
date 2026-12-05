using AppKit;
using CoreGraphics;
using Foundation;
using Microsoft.Maui.Platforms.MacOS.Platform;
using ObjCRuntime;

namespace MauiGallery;

/// <summary>
/// Builds AppKit menus from .NET MAUI menu elements, for the menu bar (<see cref="MenuBarSync"/>) and context menus
/// (<see cref="ContextMenus"/>): items, separators and submenus, with their icons, shortcuts and enabled state. An item
/// runs like it does on other platforms: Clicked, which also executes its Command.
/// </summary>
internal static class NativeMenuBuilder
{
    private const double IconSize = 16;

    public static NSMenu CreateMenu(string? title, IEnumerable<IMenuElement> elements, Action<object>? observe = null)
    {
        var menu = new NSMenu(title ?? string.Empty);
        AddItems(menu, elements, observe);
        return menu;
    }

    /// <summary>Adds the elements' items to <paramref name="menu"/>, calling <paramref name="observe"/> for each.</summary>
    public static void AddItems(NSMenu menu, IEnumerable<IMenuElement> elements, Action<object>? observe = null)
    {
        // Enabled comes from IsEnabled, which .NET MAUI already combines with the Command's CanExecute.
        menu.AutoEnablesItems = false;
        foreach (var element in elements)
        {
            switch (element)
            {
                case MenuFlyoutSeparator:
                    menu.AddItem(NSMenuItem.SeparatorItem);
                    break;
                case MenuFlyoutSubItem subItem:
                    observe?.Invoke(subItem);
                    menu.AddItem(new NSMenuItem(subItem.Text ?? string.Empty)
                    {
                        Enabled = subItem.IsEnabled,
                        Image = Icon(subItem.IconImageSource),
                        Submenu = CreateMenu(subItem.Text, subItem, observe),
                    });
                    break;
                case MenuFlyoutItem flyoutItem:
                    observe?.Invoke(flyoutItem);
                    observe?.Invoke(flyoutItem.KeyboardAccelerators);
                    menu.AddItem(CreateItem(flyoutItem));
                    break;
            }
        }
    }

    private static NSMenuItem CreateItem(MenuFlyoutItem flyoutItem)
    {
        var target = new MenuItemTarget(flyoutItem);
        var accelerator = flyoutItem.KeyboardAccelerators.FirstOrDefault();
        return new NSMenuItem(flyoutItem.Text ?? string.Empty, new Selector("menuItemClicked:"), accelerator?.Key?.ToLowerInvariant() ?? string.Empty)
        {
            Target = target,
            // NSMenuItem holds its target weakly; the represented object keeps it alive with the item.
            RepresentedObject = target,
            Enabled = flyoutItem.IsEnabled,
            Image = Icon(flyoutItem.IconImageSource),
            KeyEquivalentModifierMask = accelerator is null ? 0 : ModifierMask(accelerator.Modifiers),
        };
    }

    private static NSEventModifierMask ModifierMask(KeyboardAcceleratorModifiers modifiers)
    {
        NSEventModifierMask mask = 0;
        if (modifiers.HasFlag(KeyboardAcceleratorModifiers.Cmd))
        {
            mask |= NSEventModifierMask.CommandKeyMask;
        }

        if (modifiers.HasFlag(KeyboardAcceleratorModifiers.Ctrl))
        {
            mask |= NSEventModifierMask.ControlKeyMask;
        }

        if (modifiers.HasFlag(KeyboardAcceleratorModifiers.Shift))
        {
            mask |= NSEventModifierMask.ShiftKeyMask;
        }

        if (modifiers.HasFlag(KeyboardAcceleratorModifiers.Alt))
        {
            mask |= NSEventModifierMask.AlternateKeyMask;
        }

        return mask;
    }

    /// <summary>
    /// A menu icon. Font icons are drawn as template images, so AppKit tints them like the item's text (white when the
    /// item is highlighted), as with SF Symbols in other Mac apps' menus.
    /// </summary>
    private static NSImage? Icon(ImageSource? source)
    {
        switch (source)
        {
            case FontImageSource { Glyph: { Length: > 0 } glyph } fontSource
                when Application.Current?.Handler?.MauiContext?.Services.GetService(typeof(IFontManager)) is MacOSFontManager fonts:
            {
                var font = fonts.GetFont(Microsoft.Maui.Font.OfSize(fontSource.FontFamily, IconSize));
                var text = new NSAttributedString(glyph, new NSStringAttributes { Font = font, ForegroundColor = NSColor.Black });
                var size = text.Size;
                if (size.Width <= 0 || size.Height <= 0)
                {
                    return null;
                }

                var image = NSImage.ImageWithSize(size, false, rect =>
                {
                    text.DrawAtPoint(CGPoint.Empty);
                    return true;
                });
                image.Template = true;
                return image;
            }

            case FileImageSource { File: { Length: > 0 } file }:
            {
                var image = NSImage.ImageNamed(Path.GetFileNameWithoutExtension(file));
                image?.Size = new CGSize(IconSize, IconSize);
                return image;
            }

            default:
                return null;
        }
    }

    /// <summary>Runs a menu item the way .NET MAUI does: Clicked also executes the item's Command.</summary>
    private sealed class MenuItemTarget(MenuFlyoutItem item) : NSObject
    {
        [Export("menuItemClicked:")]
        public void MenuItemClicked(NSObject sender) => ((IMenuElement)item).Clicked();
    }
}
