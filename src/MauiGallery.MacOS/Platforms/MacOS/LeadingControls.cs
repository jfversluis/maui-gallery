using AppKit;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's SwitchHandler and StepperHandler (dotnet/maui-labs, platforms/MacOS) stretch the
// NSSwitch or NSStepper to the whole width it's arranged in, and AppKit then draws the control in the middle of it, so a
// Switch or Stepper in a VerticalStackLayout (HorizontalOptions Fill, the default) sat centered. UISwitch and UIStepper
// keep their own size, so .NET MAUI's other Apple backends show them at the leading edge; these handlers do the same.
// Remove them once the backend does.
internal static class LeadingControls
{
    public static MauiAppBuilder KeepControlsAtLeadingEdge(this MauiAppBuilder builder) =>
        builder.ConfigureMauiHandlers(handlers =>
        {
            handlers.AddHandler<Switch, LeadingSwitchHandler>();
            handlers.AddHandler<Stepper, LeadingStepperHandler>();
        });

    /// <summary>The control's own width at the leading edge of <paramref name="rect"/>, when it would fill it.</summary>
    public static Rect AtLeadingEdge(IView view, NSView platformView, Rect rect)
    {
        var width = platformView.IntrinsicContentSize.Width;
        if (width <= 0 || rect.Width <= width ||
            view.HorizontalLayoutAlignment != Microsoft.Maui.Primitives.LayoutAlignment.Fill)
        {
            return rect;
        }

        var x = ViewPlacement.IsRightToLeft(view) ? rect.Right - width : rect.X;
        return new Rect(x, rect.Y, width, rect.Height);
    }
}

/// <summary>The backend's Switch handler, keeping the switch its own size at the leading edge of its space.</summary>
internal sealed class LeadingSwitchHandler : SwitchHandler
{
    public override void PlatformArrange(Rect rect) =>
        base.PlatformArrange(LeadingControls.AtLeadingEdge(VirtualView, PlatformView, rect));
}

/// <summary>The backend's Stepper handler, keeping the stepper its own size at the leading edge of its space.</summary>
internal sealed class LeadingStepperHandler : StepperHandler
{
    public override void PlatformArrange(Rect rect) =>
        base.PlatformArrange(LeadingControls.AtLeadingEdge(VirtualView, PlatformView, rect));
}
