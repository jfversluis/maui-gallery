using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's Essentials (dotnet/maui-labs, platforms/MacOS) registers the accelerometer,
// gyroscope, compass, barometer and magnetometer as unsupported (Macs have none), but not the orientation sensor. The
// static OrientationSensor.Default then throws NotImplementedInReferenceAssemblyException, so the Sensors page couldn't
// even open. Remove this once the backend registers an orientation sensor too.
internal sealed class UnsupportedOrientationSensor : IOrientationSensor
{
    public event EventHandler<OrientationSensorChangedEventArgs>? ReadingChanged
    {
        add { }
        remove { }
    }

    public bool IsSupported => false;

    public bool IsMonitoring => false;

    public void Start(SensorSpeed sensorSpeed) => throw new FeatureNotSupportedException();

    public void Stop()
    {
    }
}

internal static class UnsupportedOrientationSensorRegistration
{
    /// <summary>Registers it before the samples fall back to <see cref="OrientationSensor.Default"/>.</summary>
    public static MauiAppBuilder UseUnsupportedOrientationSensor(this MauiAppBuilder builder)
    {
        builder.Services.TryAddSingleton<IOrientationSensor, UnsupportedOrientationSensor>();
        return builder;
    }
}
