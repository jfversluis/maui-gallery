using MauiGallery.Services;

namespace MauiGallery;

/// <summary>
/// What differs on the pages of the Impeller-drawn versions, and why. The page header shows the note above the samples.
/// Most notes describe what the Impeller backend (Platform.Maui.Impeller) doesn't implement yet; remove them as it does.
/// Each head passes the notes for its host, which take precedence over the ones every Impeller head shares, and can leave
/// out shared notes that don't apply to it (the iOS and Android heads run on the platform's own Essentials, for one).
/// </summary>
public sealed class ImpellerPlatformNotes(
    IReadOnlyDictionary<string, PlatformNote> hostNotes, IReadOnlySet<string>? sharedNotesLeftOut = null) : IPlatformNotes
{
    public const string Backend = "The Impeller backend (Platform.Maui.Impeller)";

    private const string PlatformNeutral = ".NET MAUI's platform-neutral Essentials, which the Impeller backend runs on,";

    private static readonly Dictionary<string, PlatformNote> SharedNotes = new(StringComparer.Ordinal)
    {
        ["blazor-web-view"] = new(
            "No BlazorWebView yet",
            $"{Backend} places WebView and HybridWebView over the drawn window, but has no BlazorWebView handler yet."),
        ["permissions"] = new(
            "Permission checks aren't implemented",
            $"{PlatformNeutral} doesn't implement Permissions.CheckStatusAsync or RequestAsync, so every status reads Unknown "
            + "and requesting shows no prompt. The system still asks the first time an API such as Geolocation needs access."),
        ["handler-customization"] = new(
            "The samples have no Impeller branch",
            $"The AppendToMapping steps run on {Backend}: it runs what apps add to .NET MAUI's own handler mappers. But the "
            + "samples change the native view in #if blocks for each platform, and none of them is for Impeller, so the drawn "
            + "fields keep their look. The haptic slider's ModifyMapping of the built-in Value mapping doesn't run here either."),
        ["native-view-inspector"] = new(
            "Every view is drawn",
            $"{Backend} draws the whole window itself: a control's native view is an ImpellerView node (ImpellerButtonView, "
            + "ImpellerLabelView...), as the inspector shows. The badge above each sample reads Object because it skips types "
            + "from Microsoft.Maui namespaces, looking for the platform's own control, and the drawn views live in one."),
        ["platform-specifics"] = new(
            "Platform-specifics have no effect here",
            "These attached properties target iOS, Android and Windows. The Impeller versions ignore them, as each platform "
            + "ignores the others'."),
    };

    public PlatformNote? Find(string itemId) => hostNotes.GetValueOrDefault(itemId)
        ?? (sharedNotesLeftOut?.Contains(itemId) == true ? null : SharedNotes.GetValueOrDefault(itemId));
}
