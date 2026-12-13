using MauiGallery.Services;

namespace MauiGallery;

/// <summary>What differs on the pages of the Impeller Android version, and why (on top of <see cref="ImpellerPlatformNotes"/>).</summary>
internal static class ImpellerAndroidPlatformNotes
{
    public static readonly Dictionary<string, PlatformNote> Notes = new(StringComparer.Ordinal)
    {
    };

    /// <summary>
    /// Shared notes that don't apply here: Essentials are .NET MAUI's own Android ones (the host keeps them), so permission
    /// checks and requests work as in the native gallery.
    /// </summary>
    public static readonly IReadOnlySet<string> LeftOut = new HashSet<string>(StringComparer.Ordinal) { "permissions" };
}
