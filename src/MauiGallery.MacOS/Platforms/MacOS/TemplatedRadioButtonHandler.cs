using AppKit;
using CoreGraphics;
using Microsoft.Maui.Platforms.MacOS.Handlers;
using Microsoft.Maui.Platforms.MacOS.Platform;
using MauiGallery.DesignSystem.Components;

namespace MauiGallery;

/// <summary>
/// The backend's RadioButton handler, also showing a RadioButton's ControlTemplate or View content.
/// </summary>
// TODO(maui-bug): the AppKit backend's RadioButtonHandler (dotnet/maui-labs, platforms/MacOS) always draws a native
// radio with a text title: a ControlTemplate is ignored and View content is reduced to its first text, so the
// RadioButton sample's cards and icon content didn't show. Like .NET MAUI's other backends, a templated RadioButton (or one
// whose Content is a View, which gets RadioButton.DefaultTemplate) is drawn by its template here, inside a transparent
// radio NSButton that still tracks clicks. Remove this once the backend supports templated RadioButtons.
internal sealed class TemplatedRadioButtonHandler : RadioButtonHandler
{
    private bool _templated;

    static TemplatedRadioButtonHandler()
    {
        foreach (var property in new[] { nameof(IContentView.Content), nameof(IText.Text) })
        {
            Mapper.ModifyMapping<IRadioButton, RadioButtonHandler>(property, (handler, view, previous) =>
            {
                if (handler is TemplatedRadioButtonHandler { _templated: true } templated)
                {
                    templated.UpdateTemplatedContent();
                    return;
                }

                previous?.Invoke(handler, view);
            });
        }
    }

    public static MauiAppBuilder Register(MauiAppBuilder builder) =>
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<RadioButton, TemplatedRadioButtonHandler>());

    protected override NSButton CreatePlatformView()
    {
        if (VirtualView is RadioButton radioButton && (radioButton.ControlTemplate is not null || radioButton.Content is View))
        {
            radioButton.ControlTemplate ??= RadioButton.DefaultTemplate;
            _templated = true;
            var host = new TemplateHostButton { Title = string.Empty, Bordered = false, Transparent = true };
            host.SetButtonType(NSButtonType.Radio);
            return host;
        }

        return base.CreatePlatformView();
    }

    public override Size GetDesiredSize(double widthConstraint, double heightConstraint) =>
        _templated && VirtualView is { } view ? view.CrossPlatformMeasure(widthConstraint, heightConstraint) : base.GetDesiredSize(widthConstraint, heightConstraint);

    public override void PlatformArrange(Rect rect)
    {
        base.PlatformArrange(rect);
        if (_templated)
        {
            VirtualView?.CrossPlatformArrange(new Rect(0, 0, rect.Width, rect.Height));
        }
    }

    private void UpdateTemplatedContent()
    {
        foreach (var subview in PlatformView.Subviews)
        {
            subview.RemoveFromSuperview();
        }

        if (VirtualView?.PresentedContent is IView content && MauiContext is { } context)
        {
            PlatformView.AddSubview(content.ToMacOSPlatform(context));
        }

        PlatformView.NeedsLayout = true;
    }

    /// <summary>A radio button that draws nothing itself and takes clicks on its content.</summary>
    [PlatformViewWrapper]
    private sealed class TemplateHostButton : NSButton
    {
        public override bool IsFlipped => true;

        public override NSView? HitTest(CGPoint point) => Frame.Contains(point) ? this : null;
    }
}

internal static class TemplatedRadioButtons
{
    public static MauiAppBuilder UseTemplatedRadioButtons(this MauiAppBuilder builder) => TemplatedRadioButtonHandler.Register(builder);
}
