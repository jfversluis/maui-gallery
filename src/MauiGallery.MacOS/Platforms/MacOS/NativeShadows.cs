using AppKit;
using CoreGraphics;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend (dotnet/maui-labs, platforms/MacOS) maps Shadow to the view layer's shadow
// properties, but AppKit owns those on a layer-backed view and resets them from NSView.Shadow, so no Shadow ever showed
// (Border, shapes, images, the home page hero). Setting NSView.Shadow lets AppKit configure the layer itself. Remove this once
// the backend does.
internal static class NativeShadows
{
    public static MauiAppBuilder CastImageShadows(this MauiAppBuilder builder)
    {
        Microsoft.Maui.Platforms.MacOS.Handlers.ImageHandler.Mapper.AppendToMapping(nameof(IView.Shadow),
            (handler, view) => Apply(handler.PlatformView, view.Shadow));
        return builder;
    }

    public static void Apply(NSView view, IShadow? shadow)
    {
        if (shadow is null || shadow.Paint is not SolidPaint { Color: { } color })
        {
            // Only clear a shadow this set: setting NSView.Shadow at all makes AppKit manage the layer's geometry.
            if (view.Shadow is not null)
            {
                view.Shadow = null;
            }

            return;
        }

        view.WantsLayer = true;
        view.Shadow = new NSShadow
        {
            ShadowColor = NSColor.FromSrgb(color.Red, color.Green, color.Blue, color.Alpha * shadow.Opacity),
            ShadowBlurRadius = shadow.Radius,
            // NSShadow offsets follow the view's own coordinates: y grows downward only in a flipped view.
            ShadowOffset = new CGSize(shadow.Offset.X, view.IsFlipped ? shadow.Offset.Y : -shadow.Offset.Y),
        };
    }
}
