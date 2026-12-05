using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's Border, Layout and ContentView handlers (dotnet/maui-labs, platforms/MacOS) only
// paint a SolidPaint Background and clear any other, so a gradient Brush (the home page hero and category icons, the
// clipping sample's sky) left no background at all, and white text on it disappeared in the light theme. The backend's
// base handler paints gradients for every other view, so these use it too; a Border's shape mask clips the gradient to
// its corners. Remove this once these handlers paint gradients themselves.
internal static class GradientBackgrounds
{
    public static MauiAppBuilder PaintGradientBackgrounds(this MauiAppBuilder builder)
    {
        BorderHandler.Mapper.AppendToMapping(nameof(IView.Background),
            (handler, view) => MacOSViewHandler<IBorderView, BorderNSView>.MapBackground(handler, view));
        LayoutHandler.Mapper.AppendToMapping(nameof(IView.Background),
            (handler, view) => MacOSViewHandler<Microsoft.Maui.ILayout, Microsoft.Maui.Platforms.MacOS.Platform.MacOSContainerView>.MapBackground(handler, view));
        ContentViewHandler.Mapper.AppendToMapping(nameof(IView.Background),
            (handler, view) => MacOSViewHandler<IContentView, Microsoft.Maui.Platforms.MacOS.Platform.MacOSContainerView>.MapBackground(handler, view));
        return builder;
    }
}
