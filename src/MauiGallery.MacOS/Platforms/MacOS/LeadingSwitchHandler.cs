using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

/// <summary>The backend's Switch handler, keeping the switch its own size at the leading edge of its space.</summary>
// TODO(maui-bug): the AppKit backend's SwitchHandler (dotnet/maui-labs, platforms/MacOS) stretches the NSSwitch to the
// whole width it's arranged in, and AppKit then draws the switch in the middle of it, so a Switch in a
// VerticalStackLayout (HorizontalOptions Fill, the default) sat centered. A UISwitch keeps its own size, so .NET MAUI's
// other Apple backends show it at the leading edge; this does the same. Remove this once the backend does.
internal sealed class LeadingSwitchHandler : SwitchHandler
{
    public static MauiAppBuilder Register(MauiAppBuilder builder) =>
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<Switch, LeadingSwitchHandler>());

    public override void PlatformArrange(Rect rect)
    {
        var width = PlatformView.IntrinsicContentSize.Width;
        if (width > 0 && rect.Width > width && VirtualView.HorizontalLayoutAlignment == Microsoft.Maui.Primitives.LayoutAlignment.Fill)
        {
            var x = ViewPlacement.IsRightToLeft(VirtualView) ? rect.Right - width : rect.X;
            rect = new Rect(x, rect.Y, width, rect.Height);
        }

        base.PlatformArrange(rect);
    }
}
