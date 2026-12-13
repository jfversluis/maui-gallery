namespace MauiGallery.Features.Media;

/// <summary>
/// The Media samples' services on the Impeller backend: no BlazorWebView (the backend has no handler for it yet), and
/// the Map needs no key (OpenStreetMap tiles, registered by UseMauiMapsImpeller).
/// </summary>
public static class MediaSamples
{
    public static MauiAppBuilder UseMediaSamples(this MauiAppBuilder builder) => builder;
}
