using MauiGallery.Services;

namespace MauiGallery;

/// <summary>
/// What differs on the pages of the native macOS (AppKit) version, and why. The page header shows the note above the
/// samples. Most notes describe what the .NET MAUI
/// macOS backend (dotnet/maui-labs) doesn't implement yet; remove them as it does.
/// </summary>
internal sealed class MacOSPlatformNotes : IPlatformNotes
{
    private const string Backend = "The .NET MAUI macOS (AppKit) backend";

    private static readonly Dictionary<string, PlatformNote> Notes = new(StringComparer.Ordinal)
    {
        ["activity-indicator"] = new(
            "Color doesn't apply",
            "AppKit's spinning NSProgressIndicator has no color setting. The backend tints it with a Core Image filter, "
            + "which AppKit doesn't draw, so the spinner keeps the system's gray."),
        ["carousel-view"] = new(
            "No peek or spacing between items",
            $"{Backend}'s CarouselView makes every item as wide as the carousel, so PeekAreaInsets and ItemSpacing don't "
            + "show the neighboring items."),
        ["checkbox"] = new(
            "Color doesn't apply",
            "AppKit draws a check box in the system accent color and has no setting for the color of the box or the check "
            + "mark, so Color has no effect here."),
        ["date-picker"] = new(
            "Dates follow the system's format",
            $"{Backend} shows an NSDatePicker, which formats dates with the system's settings: Format only decides whether "
            + "the time shows, and a DatePicker without a Date shows today's date instead of staying empty."),
        ["time-picker"] = new(
            "Times follow the system's clock",
            $"{Backend} shows an NSDatePicker, which uses the 12 or 24-hour clock chosen in System Settings: Format only "
            + "decides whether the seconds show, so \"HH:mm\" and \"h:mm tt\" look the same, and a TimePicker without a "
            + "Time shows midnight instead of staying empty."),
        ["progress-bar"] = new(
            "ProgressColor doesn't apply",
            "AppKit's NSProgressIndicator has no color setting and is drawn in the system accent color, so ProgressColor "
            + "has no effect here."),
        ["responsive-design"] = new(
            "Buttons keep the Mac's height",
            "An AppKit push button draws its bezel at the system's fixed height, so a Button taller than that, such as the "
            + "MinimumHeightRequest one below, gets more room around a standard-height button."),
        ["slider"] = new(
            "Only the filled track takes a color",
            "AppKit's NSSlider can color the track up to the thumb (MinimumTrackColor), but has no setting for the rest of "
            + "the track or the thumb, so MaximumTrackColor and ThumbColor have no effect here."),
        ["switch"] = new(
            "Colors don't apply",
            "AppKit's NSSwitch is drawn in the system accent color and has no color settings, so OnColor, OffColor and ThumbColor have "
            + "no effect here."),
        ["transforms"] = new(
            "No 3D rotation",
            $"{Backend}'s rotation doesn't show in AppKit, so the gallery turns views with AppKit's frame rotation instead. "
            + "That rotation is flat: RotationX and RotationY, as in Tilt in 3D, leave the view as it is."),
        ["permissions"] = new(
            "Permission checks don't reach macOS",
            $"Permissions is a static .NET MAUI API with no macOS (AppKit) implementation: {Backend} provides the other "
            + "Essentials through dependency injection, but not Permissions, so every status reads Unknown and requesting shows "
            + "no prompt. macOS still asks the first time an API such as Geolocation needs access."),
        ["title-bar"] = new(
            "Not supported by this backend yet",
            $"{Backend} doesn't map Window.TitleBar, so the buttons below are turned off. Its own MacOSWindow attached "
            + "properties set the native title bar style instead."),
        ["deep-links"] = new(
            "Links open the Mac Catalyst app",
            "This version doesn't register the mauigallery: scheme, which the Mac Catalyst version of the gallery already "
            + "owns on a Mac, and the backend has no lifecycle event for opened URLs yet. The links on this page still work "
            + "inside the app."),
    };

    public PlatformNote? Find(string itemId) => Notes.GetValueOrDefault(itemId);
}
