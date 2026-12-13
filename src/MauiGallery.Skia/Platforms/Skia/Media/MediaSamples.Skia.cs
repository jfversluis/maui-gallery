namespace MauiGallery.Features.Media;

/// <summary>
/// The Media samples' services on the Skia backend: no BlazorWebView (the backend has no handler for it yet), and the
/// Map needs no key (OpenStreetMap tiles, registered by UseMauiMapsSkia).
/// </summary>
public static class MediaSamples
{
    public static MauiAppBuilder UseMediaSamples(this MauiAppBuilder builder) => builder;
}
