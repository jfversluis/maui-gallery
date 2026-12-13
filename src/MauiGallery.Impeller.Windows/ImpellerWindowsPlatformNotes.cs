using MauiGallery.Services;

namespace MauiGallery;

/// <summary>What differs on the pages of the Impeller Windows version, and why (on top of <see cref="ImpellerPlatformNotes"/>).</summary>
internal static class ImpellerWindowsPlatformNotes
{
    private const string NoWebViews = "The Impeller backend's Windows host can't place web views over the drawn window yet";

    public static readonly Dictionary<string, PlatformNote> Notes = new(StringComparer.Ordinal)
    {
        ["web-view"] = new("No web views on Windows yet", $"{NoWebViews}, so the WebView shows the backend's placeholder."),
        ["hybrid-web-view"] = new(
            "No web views on Windows yet",
            $"{NoWebViews}, so the HybridWebView shows the backend's placeholder and the JavaScript calls have nothing to talk to."),
        ["blazor-web-view"] = new("No web views on Windows yet", $"{NoWebViews}, and the backend has no BlazorWebView handler."),
    };
}
