namespace MauiGallery.Features.NativePower;

public sealed partial class NativeOsInfo
{
    // The backend's Essentials describe the system it runs on: the browser (from its user agent) or macOS.
    private static partial string ReadBuild() => DeviceInfo.Current.Model is { Length: > 0 } model
        ? $"{DeviceInfo.Current.Platform} {DeviceInfo.Current.VersionString} ({model})"
        : $"{DeviceInfo.Current.Platform} {DeviceInfo.Current.VersionString}";

    // Neither host reports the device's thermal state through Essentials.
    private static partial string? ReadThermalState() => null;
}
