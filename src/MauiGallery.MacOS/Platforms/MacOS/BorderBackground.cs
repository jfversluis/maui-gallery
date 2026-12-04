using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's BorderHandler (dotnet/maui-labs, platforms/MacOS) only paints a SolidPaint
// Background and clears any other, so a Border with a gradient Brush (the home page hero, the category icons) has no
// background at all, and white text on it disappears in the light theme. Its base handler paints gradients for every
// other view, so Border uses that too; the Border's shape mask clips the gradient to its corners. Remove this once
// BorderHandler paints gradients itself.
internal static class BorderBackground
{
    public static MauiAppBuilder PaintBorderGradients(this MauiAppBuilder builder)
    {
        BorderHandler.Mapper.AppendToMapping(nameof(IBorderView.Background),
            (handler, border) => MacOSViewHandler<IBorderView, BorderNSView>.MapBackground(handler, border));
        return builder;
    }
}
