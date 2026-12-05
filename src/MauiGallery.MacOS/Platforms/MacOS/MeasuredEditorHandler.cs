using AppKit;
using CoreGraphics;
using Foundation;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

/// <summary>The backend's Editor handler, sized to its text when no HeightRequest is set.</summary>
// TODO(maui-bug): the AppKit backend's EditorHandler (dotnet/maui-labs, platforms/MacOS) has no measure of its own, and
// its NSScrollView reports no intrinsic size, so an Editor without a HeightRequest measured zero high and vanished
// (Editor's "Grow with the text" sample). This measures the text in a detached string, which, unlike querying the
// text view's layout manager, can't re-invalidate the view mid-layout. The backend's text view also has no inset, so
// an editor sized to its text was a single bare line; like UITextView, the text gets some room above and below.
// Remove this once the backend measures editors.
internal sealed class MeasuredEditorHandler : EditorHandler
{
    private const double MinimumWidth = 120;
    private const double VerticalInset = 6;

    public static MauiAppBuilder Register(MauiAppBuilder builder) =>
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<Editor, MeasuredEditorHandler>());

    protected override void ConnectHandler(EditorNSView platformView)
    {
        base.ConnectHandler(platformView);
        if (platformView.TextView is { } textView && textView.TextContainerInset.Height == 0)
        {
            textView.TextContainerInset = new CGSize(textView.TextContainerInset.Width, VerticalInset);
        }
    }

    public override Size GetDesiredSize(double widthConstraint, double heightConstraint)
    {
        if (VirtualView is not { } editor || PlatformView?.TextView is not { } textView)
        {
            return base.GetDesiredSize(widthConstraint, heightConstraint);
        }

        var width = IsSet(editor.Width) ? editor.Width : double.IsFinite(widthConstraint) ? widthConstraint : MinimumWidth;
        if (IsSet(editor.MaximumWidth))
        {
            width = Math.Min(width, editor.MaximumWidth);
        }

        var inset = textView.TextContainerInset;
        var padding = textView.TextContainer?.LineFragmentPadding ?? 0;
        var text = string.IsNullOrEmpty(textView.Value) ? editor.Placeholder : textView.Value;
        if (string.IsNullOrEmpty(text) || text.EndsWith('\n'))
        {
            text += "X";
        }

        var font = textView.Font ?? NSFont.SystemFontOfSize(NSFont.SystemFontSize);
        using var attributed = new NSAttributedString(text, new NSStringAttributes { Font = font });
        var textWidth = Math.Max(1, width - (2 * inset.Width) - (2 * padding));
        var bounds = attributed.BoundingRectWithSize(new CGSize(textWidth, 100_000),
            NSStringDrawingOptions.UsesLineFragmentOrigin | NSStringDrawingOptions.UsesFontLeading);
        var height = Math.Ceiling((double)bounds.Height) + (2 * inset.Height);

        if (IsSet(editor.Height))
        {
            height = editor.Height;
        }

        if (IsSet(editor.MinimumHeight))
        {
            height = Math.Max(height, editor.MinimumHeight);
        }

        if (IsSet(editor.MaximumHeight))
        {
            height = Math.Min(height, editor.MaximumHeight);
        }

        return new Size(width, double.IsFinite(heightConstraint) ? Math.Min(height, heightConstraint) : height);
    }

    private static bool IsSet(double value) => value >= 0 && double.IsFinite(value);
}

internal static class MeasuredEditors
{
    public static MauiAppBuilder UseMeasuredEditors(this MauiAppBuilder builder) => MeasuredEditorHandler.Register(builder);
}
