using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's SliderHandler (dotnet/maui-labs, platforms/MacOS) ignores MinimumTrackColor,
// though NSSlider has public API for it: TrackFillColor colors the filled part of the track. (NSSlider has no API for
// the rest of the track or the thumb.) Remove this once the backend maps it.
internal static class SliderColors
{
    public static MauiAppBuilder MapSliderTrackFill(this MauiAppBuilder builder)
    {
        SliderHandler.Mapper.AppendToMapping(nameof(ISlider.MinimumTrackColor), (handler, slider) =>
            handler.PlatformView.TrackFillColor = slider.MinimumTrackColor is { } color
                ? AppKit.NSColor.FromRgba(color.Red, color.Green, color.Blue, color.Alpha)
                : null);
        return builder;
    }
}
