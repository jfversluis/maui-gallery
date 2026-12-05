using AppKit;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's ImageButtonHandler (dotnet/maui-labs, platforms/MacOS) draws an ImageButton
// without a background as a bordered push button, whose bezel has a fixed height: WidthRequest and HeightRequest were
// ignored and the image spilled out of a small pill. On the other platforms an ImageButton is just its image, with a
// background only when one is set, so this keeps the button borderless and scales the image down to fit. Remove this
// once the backend does.
internal static class ImageButtons
{
    public static MauiAppBuilder DrawBorderlessImageButtons(this MauiAppBuilder builder)
    {
        ImageButtonHandler.Mapper.AppendToMapping(nameof(IView.Background), (handler, _) =>
        {
            handler.PlatformView.Bordered = false;
            handler.PlatformView.ImageScaling = NSImageScale.ProportionallyDown;
        });
        return builder;
    }
}
