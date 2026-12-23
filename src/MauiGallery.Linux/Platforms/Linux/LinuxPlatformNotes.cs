using MauiGallery.Services;

namespace MauiGallery;

/// <summary>
/// What differs on the pages of the Linux (GTK4) version, and why. The page header shows the note above the samples.
/// </summary>
internal sealed class LinuxPlatformNotes : IPlatformNotes
{
    // The community GTK4 backend from dotnet/maui-labs, which the Linux version runs on.
    private const string Backend = "The GTK4 backend that the Linux version runs on";

    private static readonly Dictionary<string, PlatformNote> Notes = new(StringComparer.Ordinal)
    {
        ["menu-bar"] = new(
            "Page menus don't show on Linux",
            $"{Backend} builds the GTK menu bar from the Shell's MenuBarItems and follows changes to them, but menus a "
            + "page adds don't join it in a Shell app, and shortcuts aren't shown."),
        ["keyboard-accelerators"] = new(
            "Shortcuts don't run on Linux yet",
            $"{Backend} doesn't connect KeyboardAccelerators to GTK shortcuts, and menus a page adds don't show in the menu "
            + "bar, so the shortcuts on this page do nothing. The app's own menu items run when clicked."),
        ["context-menu"] = new(
            "Menu items have no icons on Linux",
            $"{Backend} shows ContextFlyout as a GTK popover menu, but without the items' IconImageSource."),
        ["carousel-view"] = new(
            "No peek on Linux",
            $"{Backend} shows one item at a time, so PeekAreaInsets doesn't reveal the neighboring items."),
        ["indicator-view"] = new(
            "Custom indicators don't show on Linux",
            $"{Backend} draws its own dots and ignores IndicatorTemplate, so \"Design your own indicators\" shows the "
            + "standard dots."),
        ["collection-view"] = new(
            "Loading more doesn't work on Linux",
            $"{Backend} lays out lists and grids, but doesn't support RemainingItemsThreshold, so \"Load more as people "
            + "scroll\" never loads the next page."),
        ["swipe-view"] = new(
            "Execute mode doesn't run on Linux",
            $"{Backend} reveals the SwipeItems, but a full swipe in Execute mode opens the row like Reveal mode instead "
            + "of running the first item."),
        ["radio-button"] = new(
            "Some radio buttons look like check boxes on Linux",
            $"{Backend} draws a RadioButton without a GroupName as a square GTK check button, though choosing one still "
            + "unchecks the others. It shows only text Content and ignores ControlTemplate, so the last two samples show "
            + "plain buttons."),
        ["handler-customization"] = new(
            "Handler customizations don't run on Linux",
            $"{Backend} has its own handler types, whose mappers don't include .NET MAUI's EntryHandler.Mapper and "
            + "SliderHandler.Mapper, so AppendToMapping and ModifyMapping on those never run here."),
        ["platform-specifics"] = new(
            "Platform-specifics have no effect on Linux",
            "These attached properties target iOS, Android and Windows. The Linux version ignores them, as each platform "
            + "ignores the others'."),
        ["native-views"] = new(
            "GtkCalendar has no date range",
            "On Linux the calendar is GTK's GtkCalendar, which can't grey out days outside MinimumDate and MaximumDate. "
            + "Picking one moves the selection back inside the range."),
        ["map"] = new(
            "No maps on Linux yet",
            $"{Backend} has no Map handler, so the map stays empty."),
        ["hybrid-web-view"] = new(
            "Not available on Linux yet",
            $"{Backend} has no HybridWebView handler, so this page explains the control instead of showing it."),
        ["permissions"] = new(
            "Permission checks don't work on Linux",
            $"{Backend} doesn't implement Permissions.CheckStatusAsync or RequestAsync yet. They throw, and the backend "
            + "ends the app on an unhandled exception, so the samples aren't shown on Linux."),
        ["preferences-and-secure-storage"] = new(
            "SecureStorage needs a keyring on Linux",
            "SecureStorage stores secrets through libsecret's secret-tool in a Secret Service keyring such as GNOME Keyring "
            + "or KWallet. Without one, it throws instead of saving."),
        ["sensors"] = new(
            "Sensors need IIO hardware on Linux",
            "The Linux version reads sensors through the kernel's Industrial I/O (IIO) devices, which convertibles and "
            + "tablets have but most desktops and laptops don't. Without one, IsSupported is false."),
        ["haptics-and-vibration"] = new(
            "No haptics on Linux",
            "Desktop Linux can't vibrate or give haptic feedback, so IsSupported is false."),
        ["flashlight"] = new(
            "No flashlight on Linux",
            "Desktop Linux has no flashlight API, so IsSupportedAsync returns false and turning it on throws "
            + "PlatformNotSupportedException."),
        ["geocoding"] = new(
            "No geocoding on Linux",
            $"{Backend} has no geocoding service, so these calls throw PlatformNotSupportedException."),
    };

    public PlatformNote? Find(string itemId) => Notes.GetValueOrDefault(itemId);
}
