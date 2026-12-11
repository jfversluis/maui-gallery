using MauiGallery.Services;

namespace MauiGallery;

/// <summary>What differs on the pages of the Impeller browser version, and why (on top of <see cref="ImpellerPlatformNotes"/>).</summary>
internal static class ImpellerWebPlatformNotes
{
    private const string PlatformNeutral = ".NET MAUI's platform-neutral Essentials, which the browser version runs on,";

    public static readonly Dictionary<string, PlatformNote> Notes = new(StringComparer.Ordinal)
    {
        ["file-picker"] = new(
            "Not available in the browser yet",
            $"{PlatformNeutral} can't create a FilePickerFileType or PickOptions, so these samples can't run here. Browser "
            + "apps pick files with an accept string instead: FilePicker.Default.PickAsync(\"image/*\") from Platform.Maui.Impeller.Web.Essentials."),
        ["preferences-and-secure-storage"] = new(
            "SecureStorage isn't available in the browser",
            "A browser has no protected place for secrets, so SecureStorage throws PlatformNotSupportedException. Preferences "
            + "work, and are kept in the browser's local storage."),
        ["screenshot"] = new(
            "No screenshots in the browser",
            "Browsers don't let a page capture the screen without asking for screen sharing, so IsCaptureSupported is false."),
        ["flashlight"] = new(
            "No flashlight in the browser",
            "Browsers can't turn on a device's torch outside a camera stream, so IsSupportedAsync returns false."),
        ["web-view"] = new(
            "Other sites are limited in the browser",
            "WebView is an <iframe> placed over the canvas. Pages from this site work fully, but for other sites the browser "
            + "hides their address and history, and some sites refuse to be shown in a frame."),
        ["multi-window"] = new(
            "Windows float inside the page",
            "The browser version runs in one tab, so windows opened with Application.OpenWindow are drawn as framed panels "
            + "you can move, resize and close."),
    };
}
