using System.Globalization;
using MauiGallery.Features.Samples;
using Microsoft.Maui.Platform.Skia;
using SkiaSharp;

namespace MauiGallery.Features.NativePower;

// The Skia heads' Native views page code: the app's page (Features/NativePower/NativeViews), with the Skia backend's
// platform-only view. On this backend a native view is a SkiaView, a node of the drawn scene, so the control that only
// this platform has is one the app draws itself with SkiaSharp.
public sealed partial class NativeViewsPage : SamplePage
{
    public NativeViewsPage(SamplePageServices services)
        : base(services)
    {
        InitializeComponent();
        CalendarExample.NativeTarget = CalendarSample;
        PlatformOnlyExample.NativeTarget = PlatformOnlySample;
        CreatePlatformOnlyView();
    }

    private void OnCalendarDateSelected(object? sender, DateChangedEventArgs e) =>
        CalendarExample.Output = $"DateSelected: {e.NewDate:D}";

    private void OnCalendarLimitToggled(object? sender, ToggledEventArgs e)
    {
        CalendarSample.MinimumDate = e.Value ? DateTime.Today : null;
        CalendarSample.MaximumDate = e.Value ? DateTime.Today.AddDays(30) : null;
        CalendarMinimum.Value = CalendarSample.MinimumDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        CalendarMaximum.Value = CalendarSample.MaximumDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private void OnAnimateToTodayClicked(object? sender, EventArgs e) => CalendarSample.AnimateTo(DateTime.Today);

    private void OnAnimateToLaterClicked(object? sender, EventArgs e) => CalendarSample.AnimateTo(DateTime.Today.AddDays(21));

    private void CreatePlatformOnlyView()
    {
        PlatformOnlyCaption.Text = "Highlight color";
        PlatformOnlySample.Create = _ =>
        {
            var swatches = new ColorSwatches();
            swatches.ColorPicked += OnColorPicked;
            return swatches;
        };
        PlatformOnlySample.Release = view => ((ColorSwatches)view).ColorPicked -= OnColorPicked;
    }

    private void OnColorPicked(object? sender, SKColor color) =>
        PlatformOnlyExample.Output = $"ColorSwatches.Color: #{color.Red:X2}{color.Green:X2}{color.Blue:X2}";

    /// <summary>A row of color swatches drawn with SkiaSharp: a SkiaView subclass, the Skia backend's native view.</summary>
    private sealed class ColorSwatches : SkiaView
    {
        private const float Size = 28;
        private const float Gap = 8;

        private static readonly SKColor[] Colors =
        [
            new(0xFF, 0x2D, 0x55), new(0xFF, 0x95, 0x00), new(0x34, 0xC7, 0x59), new(0x00, 0x7A, 0xFF), new(0xAF, 0x52, 0xDE),
        ];

        private int _selected;

        public ColorSwatches()
        {
            HandlesInput = true;
            Cursor = SkiaCursor.Hand;
        }

        public event EventHandler<SKColor>? ColorPicked;

        public override Size Measure(double widthConstraint, double heightConstraint) =>
            new((Size * Colors.Length) + (Gap * (Colors.Length - 1)) + 4, Size + 4);

        protected override void OnPointerReleased(SkiaPointerEventArgs e)
        {
            var index = (int)((e.Position.X - 2) / (Size + Gap));
            if (index < 0 || index >= Colors.Length)
            {
                return;
            }

            _selected = index;
            Invalidate();
            ColorPicked?.Invoke(this, Colors[index]);
        }

        protected override void OnDraw(SKCanvas canvas)
        {
            using var fill = new SKPaint { IsAntialias = true };
            using var ring = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2 };
            for (var i = 0; i < Colors.Length; i++)
            {
                var center = new SKPoint(2 + (Size / 2) + (i * (Size + Gap)), 2 + (Size / 2));
                fill.Color = Colors[i];
                canvas.DrawCircle(center, i == _selected ? (Size / 2) - 4 : Size / 2, fill);
                if (i == _selected)
                {
                    ring.Color = Colors[i];
                    canvas.DrawCircle(center, (Size / 2) - 1, ring);
                }
            }
        }
    }
}
