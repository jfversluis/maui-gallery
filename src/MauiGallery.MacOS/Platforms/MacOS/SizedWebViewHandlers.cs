using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's WebView and BlazorWebView handlers (dotnet/maui-labs, platforms/MacOS) always
// measure to the whole space they're offered (or 400 when unconstrained), ignoring WidthRequest and HeightRequest, so
// the samples' HeightRequest="160" and "200" web views were 400 points tall. Remove these once the backend honors size
// requests.
internal static class WebViewSizes
{
    private const double Unconstrained = 400;

    public static MauiAppBuilder SizeWebViewsByRequests(this MauiAppBuilder builder) => builder.ConfigureMauiHandlers(handlers =>
    {
        handlers.AddHandler<WebView, SizedWebViewHandler>();
        handlers.AddHandler<Microsoft.AspNetCore.Components.WebView.Maui.BlazorWebView, SizedBlazorWebViewHandler>();
    });

    public static Size Measure(IView view, double widthConstraint, double heightConstraint) => new(
        Resolve(view.Width, view.MinimumWidth, view.MaximumWidth, widthConstraint),
        Resolve(view.Height, view.MinimumHeight, view.MaximumHeight, heightConstraint));

    private static double Resolve(double request, double minimum, double maximum, double constraint)
    {
        var size = IsSet(request) ? request : double.IsFinite(constraint) ? constraint : Unconstrained;
        if (IsSet(minimum))
        {
            size = Math.Max(size, minimum);
        }

        return IsSet(maximum) ? Math.Min(size, maximum) : size;
    }

    private static bool IsSet(double value) => value >= 0 && double.IsFinite(value);
}

/// <summary>The backend's WebView handler, sized by the view's WidthRequest and HeightRequest.</summary>
internal sealed class SizedWebViewHandler : WebViewHandler
{
    public override Size GetDesiredSize(double widthConstraint, double heightConstraint) => VirtualView is IView view
        ? WebViewSizes.Measure(view, widthConstraint, heightConstraint)
        : base.GetDesiredSize(widthConstraint, heightConstraint);
}

/// <summary>The backend's BlazorWebView handler, sized by the view's WidthRequest and HeightRequest.</summary>
internal sealed class SizedBlazorWebViewHandler : BlazorWebViewHandler
{
    public override Size GetDesiredSize(double widthConstraint, double heightConstraint) => VirtualView is IView view
        ? WebViewSizes.Measure(view, widthConstraint, heightConstraint)
        : base.GetDesiredSize(widthConstraint, heightConstraint);
}
