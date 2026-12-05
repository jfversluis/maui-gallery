using AppKit;
using CoreAnimation;
using CoreGraphics;
using Microsoft.Maui.Platforms.MacOS.Handlers;
using MauiGallery.DesignSystem.Components;

namespace MauiGallery;

/// <summary>The backend's Border handler, measured and drawn the way .NET MAUI's other backends do.</summary>
// TODO(maui-bug): the AppKit backend's BorderHandler (dotnet/maui-labs, platforms/MacOS):
// - measures its content against the space its parent offers, ignoring WidthRequest and MaximumWidthRequest, so a chat
//   bubble's text didn't wrap within the bubble (see MeasureConstraints);
// - centers the stroke on the edge it clips to, so half of it was cut off, and on some edges all of it (the dashed
//   frames of the layout samples showed only their top and left sides). The other backends inset the stroke;
// - only draws a solid stroke, so a gradient Stroke drew nothing;
// - clips the view to its shape with a layer mask, which also clips the layer's shadow: Border.Shadow never showed.
//   With a shadow, this fills the shape in a sublayer instead and lets the layer cast the shadow along the shape.
// Remove this once the backend handles these.
internal sealed class GalleryBorderHandler : BorderHandler
{
    private const string FillLayerName = "GalleryBorderFill";
    private const string StrokeLayerName = "GalleryBorderStroke";
    private const string BackgroundGradientName = "MauiGradientLayer";
    private const string ContentClipName = "GalleryBorderClip";

    public static MauiAppBuilder Register(MauiAppBuilder builder)
    {
        foreach (var key in new[]
        {
            nameof(IBorderView.Shape), nameof(IBorderView.Stroke), nameof(IBorderView.StrokeThickness),
            nameof(IBorderView.StrokeLineCap), nameof(IBorderView.StrokeLineJoin), nameof(IBorderView.StrokeDashPattern),
            nameof(IBorderView.StrokeDashOffset), nameof(IBorderView.StrokeMiterLimit), nameof(IView.Background),
            nameof(IView.Shadow), nameof(IPadding.Padding),
        })
        {
            Mapper.AppendToMapping(key, (handler, _) => (handler as GalleryBorderHandler)?.Refresh());
        }

        Mapper.AppendToMapping(nameof(IView.Shadow), (handler, view) => NativeShadows.Apply(handler.PlatformView, view.Shadow));

        return builder.ConfigureMauiHandlers(handlers =>
        {
            handlers.AddHandler<Border, GalleryBorderHandler>();
#pragma warning disable CS0618 // Frame is obsolete, but the backend still draws it with its Border handler.
            handlers.AddHandler<Frame, GalleryBorderHandler>();
#pragma warning restore CS0618
        });
    }

    // The content view this handler clipped to the border's shape, to unclip when it's replaced.
    private NSView? _clippedContent;

    protected override BorderNSView CreatePlatformView() => new LaidOutBorderView();

    protected override void ConnectHandler(BorderNSView platformView)
    {
        base.ConnectHandler(platformView);
        platformView.CrossPlatformArrange = ViewPlacement.FollowArrange(platformView.CrossPlatformArrange,
            () => (this as IViewHandler).VirtualView is IBorderView { PresentedContent: IView content } ? [content] : []);
        if (platformView is LaidOutBorderView laidOut)
        {
            laidOut.LaidOut = Refresh;
        }
    }

    protected override void DisconnectHandler(BorderNSView platformView)
    {
        if (platformView is LaidOutBorderView laidOut)
        {
            laidOut.LaidOut = null;
        }

        Unclip(null);
        base.DisconnectHandler(platformView);
    }

    public override Size GetDesiredSize(double widthConstraint, double heightConstraint)
    {
        if (PlatformView is LaidOutBorderView laidOut)
        {
            laidOut.MeasuredSinceLayout = true;
        }

        return VirtualView is { } view
            ? base.GetDesiredSize(MeasureConstraints.Width(view, widthConstraint), MeasureConstraints.Height(view, heightConstraint))
            : base.GetDesiredSize(widthConstraint, heightConstraint);
    }

    public override void PlatformArrange(Rect rect)
    {
        base.PlatformArrange(rect);
        Refresh();
    }

    private void Refresh()
    {
        // The handler's typed VirtualView and PlatformView throw once it's disconnected.
        if ((this as IViewHandler).PlatformView is not BorderNSView { Layer: { } layer } platformView)
        {
            return;
        }

        if ((this as IViewHandler).VirtualView is not IBorderView border)
        {
            return;
        }

        if (border.Shape is not { } shape)
        {
            // Without a shape the backend draws no stroke and no clip, so neither does this, and the background that a
            // shadow moved into the shape goes back on the border.
            RemoveNamed(layer, FillLayerName);
            RemoveNamed(layer, StrokeLayerName);
            layer.ShadowPath = null;
            Unclip(null);
            if (border.Background is SolidPaint { Color: { } solid })
            {
                layer.BackgroundColor = ToCGColor(solid);
            }

            if (layer.Sublayers?.FirstOrDefault(l => l.Name == BackgroundGradientName) is { } backgroundGradient)
            {
                backgroundGradient.Mask = null;
            }

            return;
        }

        var bounds = platformView.Bounds;
        if (bounds.Width <= 0 || bounds.Height <= 0 ||
            layer.Sublayers?.OfType<CAShapeLayer>().FirstOrDefault(l => l.Name is null) is not { } stroke)
        {
            return;
        }

        var thickness = Math.Max(0, border.StrokeThickness);
        var outline = ToPath(shape.PathForBounds(new Rect(0, 0, bounds.Width, bounds.Height)));

        // Some shapes (Ellipse) ignore the origin of the rectangle they're given, so the inset path is moved there.
        var inset = ToPath(shape.PathForBounds(new Rect(0, 0,
            Math.Max(0, bounds.Width - thickness), Math.Max(0, bounds.Height - thickness))))
            .CopyByTransformingPath(CGAffineTransform.MakeTranslation((nfloat)(thickness / 2), (nfloat)(thickness / 2)));

        stroke.LineWidth = (nfloat)thickness;
        stroke.Path = inset;

        UpdateGradientStroke(layer, stroke, border, inset, bounds);
        UpdateShadowFill(platformView, layer, border, outline, bounds);
    }

    private static void UpdateGradientStroke(CALayer layer, CAShapeLayer stroke, IBorderView border, CGPath path, CGRect bounds)
    {
        RemoveNamed(layer, StrokeLayerName);
        if (border.Stroke is not GradientPaint paint || border.StrokeThickness <= 0)
        {
            return;
        }

        var gradient = CreateGradient(paint, bounds);
        gradient.Name = StrokeLayerName;
        gradient.Mask = new CAShapeLayer
        {
            Frame = bounds,
            Path = path,
            FillColor = null,
            StrokeColor = ToCGColor(Colors.Black),
            LineWidth = stroke.LineWidth,
            LineCap = stroke.LineCap,
            LineJoin = stroke.LineJoin,
            MiterLimit = stroke.MiterLimit,
            LineDashPattern = stroke.LineDashPattern,
            LineDashPhase = stroke.LineDashPhase,
        };
        layer.InsertSublayerAbove(gradient, stroke);
    }

    private void UpdateShadowFill(NSView platformView, CALayer layer, IBorderView border, CGPath outline, CGRect bounds)
    {
        RemoveNamed(layer, FillLayerName);
        var backgroundGradient = layer.Sublayers?.FirstOrDefault(l => l.Name == BackgroundGradientName);
        var content = platformView.Subviews.FirstOrDefault();
        Unclip(border.Shadow is null ? null : content);
        if (border.Shadow is null)
        {
            layer.ShadowPath = null;

            // A shadowed border around this one may have clipped it; its own shape clips it more tightly.
            if (layer.Mask is null || layer.Mask.Name == ContentClipName)
            {
                layer.Mask = new CAShapeLayer { Frame = bounds, Path = outline };
            }
            if (border.Background is SolidPaint { Color: { } solid })
            {
                layer.BackgroundColor = ToCGColor(solid);
            }

            if (backgroundGradient is not null)
            {
                backgroundGradient.Mask = null;
            }

            return;
        }

        // A mask on the border would clip its shadow too, so the shape is filled in a sublayer, the content is clipped
        // on its own layer, and the border's layer casts the shadow along the shape. A clip that a shadowed border
        // around this one put on it stays.
        if (layer.Mask?.Name != ContentClipName)
        {
            layer.Mask = null;
        }

        layer.ShadowPath = outline;
        var fill = new CAShapeLayer { Name = FillLayerName, Frame = bounds, Path = outline, FillColor = null };
        if (border.Background is SolidPaint { Color: { } color })
        {
            fill.FillColor = ToCGColor(color);
        }

        layer.BackgroundColor = null;
        layer.InsertSublayer(fill, 0);
        if (backgroundGradient is not null)
        {
            backgroundGradient.Mask = new CAShapeLayer { Frame = bounds, Path = outline };
        }

        if (content is not null && (content.Layer?.Mask is null || content.Layer.Mask.Name == ContentClipName))
        {
            content.WantsLayer = true;
            var offset = CGAffineTransform.MakeTranslation(-content.Frame.X, -content.Frame.Y);
            content.Layer!.Mask = new CAShapeLayer
            {
                Name = ContentClipName,
                Frame = content.Bounds,
                Path = outline.CopyByTransformingPath(offset),
            };
            _clippedContent = content;
        }
    }

    /// <summary>Removes this handler's clip from the content it clipped, unless that's still the content to clip.</summary>
    private void Unclip(NSView? keep)
    {
        if (_clippedContent is { } clipped && clipped != keep)
        {
            if (clipped.Layer is { Mask.Name: ContentClipName } clippedLayer)
            {
                clippedLayer.Mask = null;
            }

            _clippedContent = null;
        }
    }

    private static CAGradientLayer CreateGradient(GradientPaint paint, CGRect bounds)
    {
        var gradient = new CAGradientLayer
        {
            Frame = bounds,
            Colors = paint.GradientStops.Select(stop => ToCGColor(stop.Color)).ToArray(),
            Locations = paint.GradientStops.Select(stop => new Foundation.NSNumber(stop.Offset)).ToArray(),
        };

        if (paint is LinearGradientPaint linear)
        {
            gradient.StartPoint = new CGPoint(linear.StartPoint.X, linear.StartPoint.Y);
            gradient.EndPoint = new CGPoint(linear.EndPoint.X, linear.EndPoint.Y);
        }
        else if (paint is RadialGradientPaint radial)
        {
            gradient.LayerType = CAGradientLayerType.Radial;
            gradient.StartPoint = new CGPoint(radial.Center.X, radial.Center.Y);
            gradient.EndPoint = new CGPoint(radial.Center.X + radial.Radius, radial.Center.Y + radial.Radius);
        }

        return gradient;
    }

    private static CGColor ToCGColor(Color color) => AppKit.NSColor.FromSrgb(color.Red, color.Green, color.Blue, color.Alpha).CGColor;

    private static void RemoveNamed(CALayer layer, string name)
    {
        foreach (var sublayer in layer.Sublayers?.Where(l => l.Name == name).ToArray() ?? [])
        {
            sublayer.RemoveFromSuperLayer();
        }
    }

    private static CGPath ToPath(PathF? path)
    {
        var result = new CGPath();
        if (path is null)
        {
            return result;
        }

        var index = 0;
        var points = path.Points.ToArray();
        foreach (var operation in path.SegmentTypes)
        {
            switch (operation)
            {
                case PathOperation.Move:
                    result.MoveToPoint(points[index].X, points[index].Y);
                    index++;
                    break;
                case PathOperation.Line:
                    result.AddLineToPoint(points[index].X, points[index].Y);
                    index++;
                    break;
                case PathOperation.Quad:
                    result.AddQuadCurveToPoint(points[index].X, points[index].Y, points[index + 1].X, points[index + 1].Y);
                    index += 2;
                    break;
                case PathOperation.Cubic:
                    result.AddCurveToPoint(points[index].X, points[index].Y, points[index + 1].X, points[index + 1].Y,
                        points[index + 2].X, points[index + 2].Y);
                    index += 3;
                    break;
                case PathOperation.Close:
                    result.CloseSubpath();
                    break;
            }
        }

        return result;
    }
}

/// <summary>
/// A border view that reports when it has laid out its content, so the content's clip can follow it, and leaves measuring
/// to a .NET MAUI layout around it.
/// </summary>
[PlatformViewWrapper]
internal sealed class LaidOutBorderView : BorderNSView
{
    public Action? LaidOut { get; set; }

    /// <summary>Set when the layout around this border measures it; its next layout pass then needn't.</summary>
    public bool MeasuredSinceLayout { get; set; }

    public override void Layout()
    {
        // Like ParentMeasuredContainerView: a .NET MAUI layout around the border has already measured it.
        var measure = CrossPlatformMeasure;
        if (MeasuredSinceLayout && MeasureConstraints.IsMeasuredByParent(this))
        {
            CrossPlatformMeasure = null;
        }

        MeasuredSinceLayout = false;
        try
        {
            base.Layout();
        }
        finally
        {
            CrossPlatformMeasure = measure;
        }

        LaidOut?.Invoke();
    }
}

internal static class BorderRendering
{
    public static MauiAppBuilder UseGalleryBorders(this MauiAppBuilder builder) => GalleryBorderHandler.Register(builder);
}
