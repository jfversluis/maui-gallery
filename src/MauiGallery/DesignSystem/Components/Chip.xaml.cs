namespace MauiGallery.DesignSystem.Components;

/// <summary>A small rounded label for metadata such as native mappings, platforms and "New" markers.</summary>
public partial class Chip : ContentView
{
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(Chip), string.Empty);

    public static readonly BindableProperty GlyphProperty =
        BindableProperty.Create(nameof(Glyph), typeof(string), typeof(Chip));

    public static readonly BindableProperty IsAccentProperty =
        BindableProperty.Create(nameof(IsAccent), typeof(bool), typeof(Chip), false, propertyChanged: (b, _, _) => ((Chip)b).ApplyAccent());

    // How much more room a capped chip needs before its cap grows: more than a layout pass's measures differ by.
    private const double CapHysteresis = 32;

    // The text's width on one line, measured while it isn't capped; NaN until then.
    private double _naturalTextWidth = double.NaN;

    public Chip()
    {
        InitializeComponent();
        ApplyAccent();
        TextLabel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(Label.Text) or nameof(Label.FontSize) or nameof(Label.FontFamily)
                or nameof(Label.FontAttributes))
            {
                _naturalTextWidth = double.NaN;
                TextLabel.MaximumWidthRequest = double.PositiveInfinity;
            }
        };
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string? Glyph
    {
        get => (string?)GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    public bool IsAccent
    {
        get => (bool)GetValue(IsAccentProperty);
        set => SetValue(IsAccentProperty, value);
    }

    /// <summary>
    /// The row inside the pill measures its text without a width limit, so cap the text to the space the chip gets:
    /// long text (such as a native mapping) then wraps instead of running past the edge of a phone screen. A chip can be
    /// measured at slightly different widths in one layout pass, and changing the cap invalidates the label, so moving
    /// it back and forth laid the page out again and again (on macOS until AppKit stopped the app). The cap narrows
    /// whenever the text needs it to, but only grows, or goes away, once the chip gets clearly more room.
    /// </summary>
    protected override Size MeasureOverride(double widthConstraint, double heightConstraint)
    {
        if (double.IsFinite(widthConstraint))
        {
            var glyphWidth = GlyphLabel.IsVisible ? GlyphLabel.Measure(double.PositiveInfinity, double.PositiveInfinity).Width + 6 : 0;
            var maxTextWidth = Math.Max(0, widthConstraint - Margin.HorizontalThickness - Pill.Padding.HorizontalThickness - glyphWidth);
            var cap = TextLabel.MaximumWidthRequest;
            if (!double.IsFinite(cap))
            {
                _naturalTextWidth = TextLabel.Measure(double.PositiveInfinity, double.PositiveInfinity).Width;
                if (_naturalTextWidth > maxTextWidth)
                {
                    TextLabel.MaximumWidthRequest = maxTextWidth;
                }
            }
            else if (maxTextWidth < cap - 0.5 || (maxTextWidth > cap + CapHysteresis && _naturalTextWidth > cap))
            {
                TextLabel.MaximumWidthRequest = _naturalTextWidth > maxTextWidth ? maxTextWidth : double.PositiveInfinity;
            }
        }

        return base.MeasureOverride(widthConstraint, heightConstraint);
    }

    private void ApplyAccent()
    {
        Pill.SetDynamicResource(BackgroundColorProperty, IsAccent ? "ColorAccentSubtle" : "ColorSurfaceAlt");
        TextLabel.SetDynamicResource(Label.TextColorProperty, IsAccent ? "ColorAccentText" : "ColorTextPrimary");
        GlyphLabel.SetDynamicResource(Label.TextColorProperty, IsAccent ? "ColorAccentText" : "ColorTextSecondary");
    }
}
