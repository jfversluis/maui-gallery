using AppKit;
using CoreGraphics;
using Microsoft.Maui.Platforms.MacOS.Handlers;
using MauiGallery.DesignSystem.Components;
using Microsoft.Maui.Platforms.MacOS.Platform;

namespace MauiGallery;

/// <summary>Labels that place their text vertically by VerticalTextAlignment.</summary>
// TODO(maui-bug): the AppKit backend's LabelHandler (dotnet/maui-labs, platforms/MacOS) doesn't map
// VerticalTextAlignment, and NSTextField draws its text at the top of its frame, so a label taller than its text, like
// an icon glyph centred in a square tile or the text in a pill-shaped badge, showed its text at the top. This draws the
// text lower by the label's free height, like .NET MAUI's iOS label. Remove this once the backend maps it.
internal static class VerticallyAlignedLabels
{
    public static MauiAppBuilder AlignLabelTextVertically(this MauiAppBuilder builder)
    {
        LabelHandler.Mapper.AppendToMapping(nameof(ITextAlignment.VerticalTextAlignment), (handler, label) =>
        {
            if (handler.PlatformView is VerticallyAlignedTextField field)
            {
                field.VerticalTextAlignment = label.VerticalTextAlignment;
            }
        });

        return builder;
    }
}

/// <summary>The backend's label view, drawing its text at the label's VerticalTextAlignment.</summary>
[PlatformViewWrapper]
internal sealed class VerticallyAlignedTextField : MauiNSTextField
{
    private TextAlignment _verticalTextAlignment;

    public VerticallyAlignedTextField()
    {
        // As the backend sets up its own label view.
        Editable = false;
        Selectable = false;
        Bordered = false;
        DrawsBackground = false;
        TextColor = NSColor.ControlText;
        MaximumNumberOfLines = 0;
    }

    public TextAlignment VerticalTextAlignment
    {
        get => _verticalTextAlignment;
        set
        {
            if (_verticalTextAlignment != value)
            {
                _verticalTextAlignment = value;
                NeedsDisplay = true;
            }
        }
    }

    public override void DrawRect(CGRect dirtyRect)
    {
        var offset = TextOffset();
        if (offset <= 0 || NSGraphicsContext.CurrentContext?.CGContext is not { } context)
        {
            base.DrawRect(dirtyRect);
            return;
        }

        // The view is flipped, so a positive offset moves the text down.
        context.SaveState();
        context.TranslateCTM(0, offset);
        base.DrawRect(new CGRect(dirtyRect.X, dirtyRect.Y - offset, dirtyRect.Width, dirtyRect.Height));
        context.RestoreState();
    }

    private nfloat TextOffset()
    {
        if (VerticalTextAlignment == TextAlignment.Start || Cell is not { } cell)
        {
            return 0;
        }

        var insets = TextInsets;
        var width = Bounds.Width - insets.Left - insets.Right;
        if (width <= 0)
        {
            return 0;
        }

        var text = cell.CellSizeForBounds(new CGRect(0, 0, width, nfloat.MaxValue)).Height + insets.Top + insets.Bottom;
        var free = Bounds.Height - text;
        return free <= 0 ? 0 : VerticalTextAlignment == TextAlignment.End ? free : (nfloat)Math.Floor((double)free / 2);
    }
}
