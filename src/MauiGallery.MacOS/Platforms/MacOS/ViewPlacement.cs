using AppKit;
using CoreGraphics;
using Microsoft.Maui.Platforms.MacOS.Handlers;
using ViewHandler = Microsoft.Maui.Handlers.ViewHandler;

namespace MauiGallery;

/// <summary>Places views the way .NET MAUI's other backends do where the AppKit backend doesn't.</summary>
// TODO(maui-bug): two gaps in how the AppKit backend (dotnet/maui-labs, platforms/MacOS) places views:
// - Right-to-left: it sets each view's UserInterfaceLayoutDirection, but AppKit doesn't mirror frames, so a
//   RightToLeft layout still ran from the left, and Start and End text alignment stayed left and right (the Flow
//   direction samples and the RTL button on every stage). .NET MAUI's iOS backend mirrors each child's frame in a
//   right-to-left parent when it arranges it, and its text alignment follows the direction; this does the same.
// - Rotation: it sets the layer's transform, but AppKit owns the layer of a layer-backed view and puts the transform
//   back to identity once the view is in a window, so Rotation never showed (the Transforms samples stayed upright).
//   AppKit's own frame rotation sticks, so this rotates the frame instead, around the view's anchor. RotationX and
//   RotationY have no AppKit equivalent and still don't show.
// Both are applied after a layout, content view or border arranges its children, and after a transform property
// changes. Remove this once the backend mirrors and rotates views itself.
internal static class ViewPlacement
{
    private static readonly string[] PlacementKeys =
    [
        nameof(IView.Rotation), nameof(IView.AnchorX), nameof(IView.AnchorY), nameof(IView.Scale),
        nameof(IView.ScaleX), nameof(IView.ScaleY), nameof(IView.TranslationX), nameof(IView.TranslationY),
        nameof(IView.FlowDirection),
    ];

    /// <summary>The label mappings after which the backend has built the label's attributed string again.</summary>
    public static readonly string[] LabelTextKeys =
    [
        nameof(ILabel.Text), nameof(Label.TextType), nameof(ITextStyle.TextColor), nameof(ITextStyle.Font),
        nameof(ITextStyle.CharacterSpacing), nameof(ILabel.TextDecorations), nameof(ILabel.LineHeight),
        nameof(Label.TextTransform), nameof(ITextAlignment.HorizontalTextAlignment), nameof(Label.LineBreakMode),
        nameof(Label.FormattedText),
    ];

    private const string EnsureKey = "GalleryViewPlacement";

    private static readonly Dictionary<string, Action<IElementHandler, IElement>?> Patched = [];

    public static MauiAppBuilder PlaceViewsLikeMaui(this MauiAppBuilder builder)
    {
        EnsureMapped();

        // The backend reassigns the shared mappings above in the static constructor of each of its handler types, which
        // runs when the first handler of that type is created. Every handler maps this key of its own when it's
        // connected, after that, so the placement mappings go back on before any view could need them.
        ViewHandler.ViewMapper.AppendToMapping(EnsureKey, (handler, view) =>
        {
            EnsureMapped();
            Place(handler, view);
        });

        // The label handler bakes the alignment into the attributed string each time it rebuilds the text.
        foreach (var key in LabelTextKeys)
        {
            LabelHandler.Mapper.AppendToMapping(key, (handler, view) => AlignText(handler.PlatformView, view));
        }

        EntryHandler.Mapper.AppendToMapping(nameof(ITextAlignment.HorizontalTextAlignment),
            (handler, view) => AlignText(handler.PlatformView, view));
        return DirectionalEntryHandler.Register(builder);
    }

    /// <summary>Follows the backend's view mappings with this placement, unless they already are.</summary>
    private static void EnsureMapped()
    {
        foreach (var key in PlacementKeys)
        {
            if (Patched.TryGetValue(key, out var patched) && ViewHandler.ViewMapper.GetProperty(key) == patched)
            {
                continue;
            }

            ViewHandler.ViewMapper.AppendToMapping(key, key == nameof(IView.FlowDirection) ? OnFlowDirectionChanged : Place);
            Patched[key] = ViewHandler.ViewMapper.GetProperty(key);
        }
    }

    /// <summary>Wraps a container's arrange so its children are placed again after the backend has placed them.</summary>
    public static Func<Rect, Size>? FollowArrange(Func<Rect, Size>? arrange, Func<IEnumerable<IView>> children) =>
        arrange is null
            ? null
            : bounds =>
            {
                var size = arrange(bounds);
                foreach (var child in children())
                {
                    Place(child.Handler?.PlatformView as NSView, child);
                }

                return size;
            };

    private static void Place(IElementHandler handler, IElement view)
    {
        if (view is IView virtualView)
        {
            Place(handler.PlatformView as NSView, virtualView);
        }
    }

    /// <summary>
    /// Realigns a text control's text when the direction it inherits has changed since it was last arranged: .NET MAUI
    /// lays the views out again when a parent's direction changes, but doesn't map the children's own FlowDirection.
    /// </summary>
    public static void FollowDirection(IElementHandler handler, ref bool? wasRightToLeft)
    {
        if (handler.VirtualView is not { } view)
        {
            return;
        }

        // Text is first aligned left to right, before the view knows its parent's direction.
        var rightToLeft = IsRightToLeft(view);
        if ((wasRightToLeft ?? false) != rightToLeft)
        {
            handler.UpdateValue(nameof(ITextAlignment.HorizontalTextAlignment));
        }

        wasRightToLeft = rightToLeft;
    }

    private static void OnFlowDirectionChanged(IElementHandler handler, IElement view)
    {
        // A container lays its children out again, mirrored or not. Text controls realign when they're arranged next.
        if (handler.PlatformView is NSView platformView && view is Microsoft.Maui.ILayout or IContentView or IBorderView)
        {
            platformView.NeedsLayout = true;
        }

        Place(handler, view);
    }

    private static void Place(NSView? view, IView virtualView)
    {
        var frame = virtualView.Frame;
        var mirrored = MirroredIn(view, virtualView);
        var rotation = virtualView.Rotation;
        if (view is null || frame.Width <= 0 || frame.Height <= 0 ||
            (mirrored is null && rotation == 0 && view.FrameRotation == 0))
        {
            return;
        }

        if (mirrored is { } parentWidth)
        {
            frame = new Rect(parentWidth - frame.Right, frame.Y, frame.Width, frame.Height);

            // A switch or stepper keeps its own size at the leading edge, here the right (see LeadingControls).
            if (view is NSSwitch or NSStepper && virtualView.HorizontalLayoutAlignment == Microsoft.Maui.Primitives.LayoutAlignment.Fill &&
                view.IntrinsicContentSize.Width is var controlWidth && controlWidth > 0 && frame.Width > controlWidth)
            {
                frame = new Rect(frame.Right - controlWidth, frame.Y, controlWidth, frame.Height);
            }
        }

        // The frame the backend gives the unrotated view: translated, and scaled around the anchor.
        var scaleX = Positive(virtualView.Scale * virtualView.ScaleX);
        var scaleY = Positive(virtualView.Scale * virtualView.ScaleY);
        var target = new CGRect(
            frame.X + virtualView.TranslationX + (virtualView.AnchorX * frame.Width * (1 - scaleX)),
            frame.Y + virtualView.TranslationY + (virtualView.AnchorY * frame.Height * (1 - scaleY)),
            frame.Width * scaleX,
            frame.Height * scaleY);
        var bounds = view.Bounds;
        view.FrameRotation = 0;
        view.Frame = target;
        view.Bounds = new CGRect(bounds.X, bounds.Y, frame.Width, frame.Height);
        if (rotation == 0)
        {
            return;
        }

        // In the backend's flipped containers a positive frame rotation turns clockwise, as Rotation does.
        view.FrameCenterRotation = (nfloat)rotation;

        // Frame rotation turns around the center; move the view so it turns around its anchor instead.
        var dx = (virtualView.AnchorX - 0.5) * target.Width;
        var dy = (virtualView.AnchorY - 0.5) * target.Height;
        var (sin, cos) = Math.SinCos(rotation * Math.PI / 180);
        var shiftX = dx - ((dx * cos) - (dy * sin));
        var shiftY = dy - ((dx * sin) + (dy * cos));
        if (shiftX != 0 || shiftY != 0)
        {
            view.SetFrameOrigin(new CGPoint(view.Frame.X + shiftX, view.Frame.Y + shiftY));
        }
    }

    /// <summary>The width to mirror the view's frame within, when its parent lays out right to left.</summary>
    private static double? MirroredIn(NSView? view, IView virtualView) =>
        virtualView is Element { Parent: IView parent } && IsRightToLeft(parent) &&
        parent is not IScrollView && view?.Superview is { } superview && superview is not NSClipView
            ? superview.Bounds.Width
            : null;

    /// <summary>Aligns Start and End text to the right and left in a right-to-left view.</summary>
    private static void AlignText(NSTextField field, ITextAlignment view)
    {
        if (!IsRightToLeft(view))
        {
            return;
        }

        var alignment = view.HorizontalTextAlignment switch
        {
            TextAlignment.Start => NSTextAlignment.Right,
            TextAlignment.End => NSTextAlignment.Left,
            _ => (NSTextAlignment?)null,
        };
        if (alignment is not { } aligned)
        {
            return;
        }

        field.Alignment = aligned;
        RewriteParagraphs(field, style => style.Alignment = aligned);
    }

    /// <summary>Changes the paragraph styles the backend baked into a label's attributed string.</summary>
    public static void RewriteParagraphs(NSTextField field, Action<NSMutableParagraphStyle> change)
    {
        if (field.AttributedStringValue is not { Length: > 0 } text)
        {
            return;
        }

        var rewritten = new Foundation.NSMutableAttributedString(text);
        text.EnumerateAttribute(NSStringAttributeKey.ParagraphStyle, new Foundation.NSRange(0, text.Length),
            default, (Foundation.NSObject value, Foundation.NSRange range, ref bool _) =>
            {
                if (value is NSParagraphStyle style && style.MutableCopy() is NSMutableParagraphStyle copy)
                {
                    change(copy);
                    rewritten.AddAttribute(NSStringAttributeKey.ParagraphStyle, copy, range);
                }
            });
        field.AttributedStringValue = rewritten;
    }

    // IView.FlowDirection is the view's own setting, MatchParent by default; the direction it inherits is the effective one.
    public static bool IsRightToLeft(object view) => view is IVisualElementController controller
        ? controller.EffectiveFlowDirection.HasFlag(EffectiveFlowDirection.RightToLeft)
        : view is IView { FlowDirection: FlowDirection.RightToLeft };

    private static double Positive(double scale) => double.IsFinite(scale) && scale > 0 ? scale : 1;
}
