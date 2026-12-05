using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

/// <summary>
/// Draws shapes and BoxViews the way .NET MAUI does on its other platforms: its own <see cref="ShapeDrawable"/> in a
/// graphics view, here the backend's <see cref="MacOSGraphicsView"/>.
/// </summary>
// TODO(maui-bug): the AppKit backend's ShapeViewHandler (dotnet/maui-labs, platforms/MacOS) builds a CAShapeLayer
// that only takes solid colors, ignores FillRule, StrokeDashOffset and StrokeMiterLimit, and keeps the path it built for
// the view's first size: gradient fills were empty, a Path's Aspect="Uniform" heart stayed tiny and EvenOdd geometries
// weren't cut out. Remove this once the backend draws shapes with ShapeDrawable or matches it.
internal sealed class DrawnShapeViewHandler() : MacOSViewHandler<IShapeView, MacOSGraphicsView>(Mapper)
{
    public static readonly IPropertyMapper<IShapeView, DrawnShapeViewHandler> Mapper =
        new PropertyMapper<IShapeView, DrawnShapeViewHandler>(ViewMapper)
        {
            [nameof(IShapeView.Shape)] = Redraw,
            [nameof(IShapeView.Fill)] = Redraw,
            [nameof(IShapeView.Aspect)] = Redraw,
            [nameof(IShapeView.Stroke)] = Redraw,
            [nameof(IShapeView.StrokeThickness)] = Redraw,
            [nameof(IShapeView.StrokeDashPattern)] = Redraw,
            [nameof(IShapeView.StrokeDashOffset)] = Redraw,
            [nameof(IShapeView.StrokeLineCap)] = Redraw,
            [nameof(IShapeView.StrokeLineJoin)] = Redraw,
            [nameof(IShapeView.StrokeMiterLimit)] = Redraw,
            [nameof(Polygon.FillRule)] = Redraw,
            [nameof(BoxView.CornerRadius)] = Redraw,
            [nameof(IView.Background)] = MapShapeBackground,
            [nameof(IView.Shadow)] = (handler, view) => NativeShadows.Apply(handler.PlatformView, view.Shadow),
        };

    private readonly ShapeDrawable _drawable = new();

    protected override MacOSGraphicsView CreatePlatformView() => new() { Drawable = new StretchingDrawable(this) };

    /// <summary>Draws the shape, first stretching a Path, Polygon or Polyline to the view as its Aspect asks.</summary>
    // .NET MAUI only applies Aspect in its platform builds (Shape.TransformPathForBounds is #if PLATFORM), and the
    // AppKit backend uses its platform-neutral build, so a Path with Aspect="Uniform" kept its own coordinates: the
    // Paths sample's heart stayed 16 points wide in the corner of its 160 x 110 box. This applies the same transform.
    private sealed class StretchingDrawable(DrawnShapeViewHandler handler) : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            handler._drawable.UpdateRenderTransform(
                (handler as IViewHandler).VirtualView is IShapeView { Shape: Shape shape and (Microsoft.Maui.Controls.Shapes.Path or Polygon or Polyline) }
                    ? StretchTransform(shape, dirtyRect)
                    : null);
            handler._drawable.Draw(canvas, dirtyRect);
        }

        private static System.Numerics.Matrix3x2? StretchTransform(Shape shape, RectF viewBounds)
        {
            var path = ((IShape)shape).PathForBounds(viewBounds);
            var pathBounds = path.GetBoundsByFlattening(1);
            var inset = shape.Stroke is null ? 0 : (float)shape.StrokeThickness;
            var bounds = new RectF(viewBounds.X + (inset / 2), viewBounds.Y + (inset / 2), viewBounds.Width - inset, viewBounds.Height - inset);
            if (shape.Aspect == Stretch.None)
            {
                var dx = bounds.Left > pathBounds.Left ? bounds.Left - pathBounds.Left
                    : pathBounds.Right > bounds.Right ? bounds.Right - pathBounds.Right : 0;
                var dy = bounds.Top > pathBounds.Top ? bounds.Top - pathBounds.Top
                    : pathBounds.Bottom > bounds.Bottom ? bounds.Bottom - pathBounds.Bottom : 0;
                return dx == 0 && dy == 0 ? null : System.Numerics.Matrix3x2.CreateTranslation(dx, dy);
            }

            var scaleX = Finite(bounds.Width / pathBounds.Width);
            var scaleY = Finite(bounds.Height / pathBounds.Height);
            switch (shape.Aspect)
            {
                case Stretch.Fill:
                    return System.Numerics.Matrix3x2.CreateScale(scaleX, scaleY) *
                        System.Numerics.Matrix3x2.CreateTranslation(bounds.Left - (scaleX * pathBounds.Left), bounds.Top - (scaleY * pathBounds.Top));
                case Stretch.Uniform:
                    var min = Math.Min(scaleX, scaleY);
                    return System.Numerics.Matrix3x2.CreateScale(min) * System.Numerics.Matrix3x2.CreateTranslation(
                        bounds.Left - (min * pathBounds.Left) + ((bounds.Width - (min * pathBounds.Width)) / 2),
                        bounds.Top - (min * pathBounds.Top) + ((bounds.Height - (min * pathBounds.Height)) / 2));
                default:
                    var max = Math.Max(scaleX, scaleY);
                    return System.Numerics.Matrix3x2.CreateScale(max) *
                        System.Numerics.Matrix3x2.CreateTranslation(bounds.Left - (max * pathBounds.Left), bounds.Top - (max * pathBounds.Top));
            }
        }

        private static float Finite(float value) => float.IsFinite(value) ? value : 0;
    }

    private static void Redraw(DrawnShapeViewHandler handler, IShapeView shapeView)
    {
        handler._drawable.UpdateShapeView(shapeView);
        handler._drawable.UpdateWindingMode(FillRuleOf(shapeView) == FillRule.Nonzero ? WindingMode.NonZero : WindingMode.EvenOdd);
        handler.PlatformView.Invalidate();
    }

    // A BoxView's Fill falls back to its Background, so it's drawn within the rounded shape rather than as a square
    // layer behind it, as on the other platforms.
    private static void MapShapeBackground(DrawnShapeViewHandler handler, IShapeView shapeView)
    {
        if (shapeView is BoxView)
        {
            Redraw(handler, shapeView);
        }
        else
        {
            MapBackground(handler, shapeView);
        }
    }

    private static FillRule FillRuleOf(IShapeView shapeView) => shapeView switch
    {
        Polygon polygon => polygon.FillRule,
        Polyline polyline => polyline.FillRule,
        Microsoft.Maui.Controls.Shapes.Path { Data: PathGeometry geometry } => geometry.FillRule,
        Microsoft.Maui.Controls.Shapes.Path { Data: GeometryGroup group } => group.FillRule,
        _ => FillRule.EvenOdd,
    };
}

internal static class DrawnShapes
{
    public static MauiAppBuilder UseDrawnShapes(this MauiAppBuilder builder) => builder.ConfigureMauiHandlers(handlers =>
    {
        handlers.AddHandler<IShapeView, DrawnShapeViewHandler>();
        handlers.AddHandler<BoxView, DrawnShapeViewHandler>();
        handlers.AddHandler<Rectangle, DrawnShapeViewHandler>();
        handlers.AddHandler<RoundRectangle, DrawnShapeViewHandler>();
        handlers.AddHandler<Ellipse, DrawnShapeViewHandler>();
        handlers.AddHandler<Line, DrawnShapeViewHandler>();
        handlers.AddHandler<Polyline, DrawnShapeViewHandler>();
        handlers.AddHandler<Polygon, DrawnShapeViewHandler>();
        handlers.AddHandler<Microsoft.Maui.Controls.Shapes.Path, DrawnShapeViewHandler>();
    });
}
