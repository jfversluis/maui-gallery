using Microsoft.Maui.Platform.Skia.Handlers;
using PlatformView = Microsoft.Maui.Platform.Skia.SkiaView;

namespace MauiGallery.Features.NativePower;

/// <summary>
/// Hosts a native view that your code creates, for a control that exists on one platform only. Its handler
/// calls <see cref="Create"/> once, sizes the view like any other, and calls <see cref="Release"/> when it disconnects.
/// </summary>
/// <remarks>On the Skia backend a native view is a <c>SkiaView</c>, a node of the drawn scene.</remarks>
public sealed class PlatformViewHost : View
{
    /// <summary>Creates the native view. Set it before the host is shown.</summary>
    public Func<IMauiContext, PlatformView>? Create { get; set; }

    /// <summary>Undoes what <see cref="Create"/> did, such as unsubscribing from native events.</summary>
    public Action<PlatformView>? Release { get; set; }
}

// SkiaViewHandler is the Skia backend's base handler: it measures the drawn view and places it in the MAUI layout.
public sealed class PlatformViewHostHandler() : SkiaViewHandler<PlatformViewHost, PlatformView>(SkiaViewHandler.ViewMapper)
{
    protected override PlatformView CreatePlatformView() =>
        VirtualView.Create?.Invoke(MauiContext!)
        ?? throw new InvalidOperationException($"Set {nameof(PlatformViewHost)}.{nameof(PlatformViewHost.Create)} before the view is shown.");

    protected override void DisconnectHandler(PlatformView platformView)
    {
        VirtualView?.Release?.Invoke(platformView);
        base.DisconnectHandler(platformView);
    }
}
