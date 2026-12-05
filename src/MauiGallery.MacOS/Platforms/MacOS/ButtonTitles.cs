using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's ButtonHandler (dotnet/maui-labs, platforms/MacOS) draws the title from an
// attributed string with the text color baked in, built only when CharacterSpacing is mapped. Changing TextColor only
// sets ContentTintColor, which the attributed title overrides, and changing Text or Font replaces it with a plain
// title: after a theme switch, styled buttons kept the old theme's text color (dark text on dark buttons). Rebuilding
// the attributed title after each of those keeps the color current. Remove this once the backend does it itself.
internal static class ButtonTitles
{
    public static MauiAppBuilder RefreshButtonTitles(this MauiAppBuilder builder)
    {
        foreach (var property in new[] { nameof(IText.Text), nameof(ITextStyle.TextColor), nameof(ITextStyle.Font) })
        {
            ButtonHandler.Mapper.AppendToMapping(property, ButtonHandler.MapCharacterSpacing);
        }

        return builder;
    }
}
