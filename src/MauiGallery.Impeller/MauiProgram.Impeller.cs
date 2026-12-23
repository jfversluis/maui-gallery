using CommunityToolkit.Mvvm.Messaging;
using IconFont.Maui.FluentIcons;
using MauiGallery.DesignSystem.Components;
using MauiGallery.Features.Catalog;
using MauiGallery.Features.Media;
using MauiGallery.Features.NativePower;
using MauiGallery.Features.PlatformApis;
using MauiGallery.Services;
using Microsoft.Maui.Foldable;
using Microsoft.Maui.Platform.Impeller.Maps;
using Platform.Maui.Themes.Impeller;

namespace MauiGallery;

/// <summary>
/// The Impeller heads' startup: the app's MauiProgram, minus the host. Each head calls its backend's
/// <c>UseMauiAppImpeller...</c> (instead of <c>UseMauiApp</c>) and its Essentials, then <see cref="ConfigureGallery"/>.
/// The same as src/MauiGallery.Skia's.
/// </summary>
public static class MauiProgram
{
    /// <summary>
    /// Creates the app. The Impeller hosts take a factory rather than a type, so the app's services are passed here, as
    /// <c>UseMauiApp&lt;App&gt;</c> would resolve them.
    /// </summary>
    public static App CreateApp(IServiceProvider services) =>
        new(services.GetRequiredService<IThemeService>(), services.GetRequiredService<GalleryWindowFactory>());

    public static MauiAppBuilder ConfigureGallery(this MauiAppBuilder builder, IPlatformNotes notes)
    {
        PageLoadTrace.BeginStartup();
        builder
            // The Map, drawn by Impeller from OpenStreetMap tiles: no key needed.
            .UseMauiMapsImpeller()
            .UseFluentIcons()
            .UseImpellerThemes()
            .UseFoldable()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Inter-Regular.ttf", "Inter");
                fonts.AddFont("Inter-Medium.ttf", "InterMedium");
                fonts.AddFont("Inter-SemiBold.ttf", "InterSemiBold");
                fonts.AddFont("Inter-Bold.ttf", "InterBold");
                fonts.AddFont("CascadiaCode-Regular.ttf", "CascadiaCode");
            })
            .ConfigureMauiHandlers(_ => BorderlessEntry.Register())
            .ConfigureBorderlessEntry()
            .UseNativePowerSamples()
            .UsePlatformApisCoreSamples()
            .UsePlatformApisDeviceSamples()
            .UseMediaSamples();

        // Preferences, Browser, Clipboard, AppInfo and DeviceInfo come from the head's Essentials (UseWebEssentials,
        // UseImpellerMacOSEssentials), which .NET MAUI connects to the static facades when the app is built. So only the
        // messenger and the head's page notes are registered here; GalleryServices registers the rest.
        var catalog = new GalleryCatalog();
        builder.Services
            .AddSingleton<IMessenger>(WeakReferenceMessenger.Default)
            .AddSingleton(notes)
            .AddAppServices(catalog)
            .AddShell()
            .AddPages(catalog);
        return builder;
    }
}
