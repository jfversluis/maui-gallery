using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

/// <summary>The backend's SwipeView handler, sized to its content.</summary>
// TODO(maui-bug): the AppKit backend's SwipeViewHandler (dotnet/maui-labs, platforms/MacOS) never measures its content, so
// a SwipeView without a HeightRequest measured 0 x 0 and every swipe sample was empty. Remove this once it does.
internal sealed class MeasuredSwipeViewHandler : SwipeViewHandler
{
    public static MauiAppBuilder Register(MauiAppBuilder builder) =>
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<SwipeView, MeasuredSwipeViewHandler>());

    public override Size GetDesiredSize(double widthConstraint, double heightConstraint)
    {
        if (VirtualView is not IView swipeView || VirtualView.Content is not IView content)
        {
            return base.GetDesiredSize(widthConstraint, heightConstraint);
        }

        var measured = content.Measure(widthConstraint, heightConstraint);
        return new Size(
            Resolve(swipeView.Width, swipeView.MinimumWidth, swipeView.MaximumWidth, measured.Width),
            Resolve(swipeView.Height, swipeView.MinimumHeight, swipeView.MaximumHeight, measured.Height));
    }

    public override void PlatformArrange(Rect rect)
    {
        VirtualView?.Content?.Arrange(new Rect(0, 0, rect.Width, rect.Height));
        base.PlatformArrange(rect);
    }

    private static double Resolve(double request, double minimum, double maximum, double measured)
    {
        var size = IsSet(request) ? request : measured;
        if (IsSet(minimum))
        {
            size = Math.Max(size, minimum);
        }

        return IsSet(maximum) ? Math.Min(size, maximum) : size;
    }

    private static bool IsSet(double value) => value >= 0 && double.IsFinite(value);
}

internal static class MeasuredSwipeViews
{
    public static MauiAppBuilder UseMeasuredSwipeViews(this MauiAppBuilder builder) => MeasuredSwipeViewHandler.Register(builder);
}
