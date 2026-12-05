using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

/// <summary>The backend's Entry handler, realigning its text when the direction it inherits changes.</summary>
// TODO(maui-bug): see ViewPlacement. Remove this with it.
internal sealed class DirectionalEntryHandler : EntryHandler
{
    private bool? _wasRightToLeft;

    public static MauiAppBuilder Register(MauiAppBuilder builder) =>
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<Entry, DirectionalEntryHandler>());

    public override void PlatformArrange(Rect rect)
    {
        base.PlatformArrange(rect);
        ViewPlacement.FollowDirection(this, ref _wasRightToLeft);
    }
}
