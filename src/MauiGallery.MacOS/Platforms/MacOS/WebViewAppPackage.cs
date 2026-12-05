using Foundation;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's WebViewHandler (dotnet/maui-labs, platforms/MacOS) passes a relative Source such
// as web/index.html to WKWebView as a URL, so a page packaged with the app (a MauiAsset) never loads; other platforms
// load it from the app package. This loads it from the bundle's resources, where MauiAsset files go, with read access to
// them so its links and style sheet work. Remove this once the backend loads app package files itself.
internal static class WebViewAppPackage
{
    public static MauiAppBuilder LoadWebViewAppPackageFiles(this MauiAppBuilder builder)
    {
        WebViewHandler.Mapper.ModifyMapping<IWebView, WebViewHandler>(nameof(IWebView.Source), (handler, view, previous) =>
        {
            if (view.Source is UrlWebViewSource { Url: { Length: > 0 } url }
                && !Uri.TryCreate(url, UriKind.Absolute, out _)
                && NSBundle.MainBundle.ResourcePath is { } resources
                && File.Exists(Path.Combine(resources, url)))
            {
                handler.PlatformView.LoadFileUrl(NSUrl.FromFilename(Path.Combine(resources, url)), NSUrl.FromFilename(resources));
                return;
            }

            previous?.Invoke(handler, view);
        });
        return builder;
    }
}
