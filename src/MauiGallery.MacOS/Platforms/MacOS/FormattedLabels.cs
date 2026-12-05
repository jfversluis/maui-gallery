using AppKit;
using Foundation;
using Microsoft.Maui.Platforms.MacOS.Handlers;
using Microsoft.Maui.Platforms.MacOS.Platform;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's LabelHandler (dotnet/maui-labs, platforms/MacOS) draws FormattedText with only
// each span's own font and line height, so a span without them gets the 13pt system font and default line spacing
// instead of the label's: the code viewer's highlighted code wasn't monospaced and drifted away from its line numbers.
// .NET MAUI's other backends let spans inherit the label's font, line height and alignment. This builds the text that
// way, after the backend's mapping. Remove it once the backend inherits them itself.
internal static class FormattedLabels
{
    public static MauiAppBuilder InheritLabelTextStyleInSpans(this MauiAppBuilder builder)
    {
        foreach (var property in new[]
        {
            nameof(Label.FormattedText), nameof(Label.LineHeight), nameof(ITextStyle.Font), nameof(ITextStyle.TextColor),
            nameof(ITextAlignment.HorizontalTextAlignment),
        })
        {
            LabelHandler.Mapper.AppendToMapping(property, Apply);
        }

        return builder;
    }

    private static void Apply(LabelHandler handler, ILabel label)
    {
        if (label is not Label { FormattedText.Spans.Count: > 0 } mauiLabel
            || handler.MauiContext?.Services.GetService(typeof(IFontManager)) is not MacOSFontManager fonts)
        {
            return;
        }

        var labelFont = label.Font;
        var text = new NSMutableAttributedString();
        foreach (var span in mauiLabel.FormattedText.Spans)
        {
            var bold = (span.FontAttributes == FontAttributes.None ? mauiLabel.FontAttributes : span.FontAttributes).HasFlag(FontAttributes.Bold);
            var italic = (span.FontAttributes == FontAttributes.None ? mauiLabel.FontAttributes : span.FontAttributes).HasFlag(FontAttributes.Italic);
            var font = Microsoft.Maui.Font.OfSize(
                span.FontFamily ?? labelFont.Family,
                span.FontSize > 0 ? span.FontSize : labelFont.Size,
                bold ? FontWeight.Bold : labelFont.Weight,
                italic ? FontSlant.Italic : labelFont.Slant);

            var lineHeight = span.LineHeight >= 0 ? span.LineHeight : mauiLabel.LineHeight;
            var paragraph = new NSMutableParagraphStyle
            {
                Alignment = mauiLabel.HorizontalTextAlignment switch
                {
                    TextAlignment.Center => NSTextAlignment.Center,
                    TextAlignment.End => NSTextAlignment.Right,
                    _ => NSTextAlignment.Left,
                },
                LineBreakMode = NSLineBreakMode.ByWordWrapping,
            };
            if (lineHeight >= 0)
            {
                paragraph.LineHeightMultiple = (nfloat)lineHeight;
            }

            var attributes = new NSStringAttributes
            {
                Font = fonts.GetFont(font),
                ParagraphStyle = paragraph,
                ForegroundColor = ToNSColor(span.TextColor ?? label.TextColor),
                BackgroundColor = span.BackgroundColor is { } background ? ToNSColor(background) : null,
            };
            if (span.CharacterSpacing != 0)
            {
                attributes.KerningAdjustment = (float)span.CharacterSpacing;
            }

            if (span.TextDecorations.HasFlag(TextDecorations.Underline))
            {
                attributes.UnderlineStyle = (int)NSUnderlineStyle.Single;
            }

            if (span.TextDecorations.HasFlag(TextDecorations.Strikethrough))
            {
                attributes.StrikethroughStyle = (int)NSUnderlineStyle.Single;
            }

            text.Append(new NSAttributedString(span.Text ?? string.Empty, attributes));
        }

        handler.PlatformView.AttributedStringValue = text;
        handler.PlatformView.InvalidateIntrinsicContentSize();
    }

    private static NSColor? ToNSColor(Color? color) =>
        color is null ? null : NSColor.FromRgba((nfloat)color.Red, (nfloat)color.Green, (nfloat)color.Blue, (nfloat)color.Alpha);
}
