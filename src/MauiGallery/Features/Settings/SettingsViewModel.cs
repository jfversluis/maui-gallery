using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MauiGallery.Services;
using Microsoft.Extensions.Logging;

namespace MauiGallery.Features.Settings;

public sealed partial class SettingsViewModel : ObservableObject, IRecipient<ThemePreferenceChangedMessage>
{
    private const string RepositoryUrl = "https://github.com/jfversluis/maui-gallery";
    private const string MauiPlatformsUrl = "https://github.com/shinyorg/mauiplatforms";

    private readonly IThemeService _themeService;
    private readonly IBrowser _browser;
    private readonly ILogger<SettingsViewModel> _logger;

    public SettingsViewModel(
        IThemeService themeService,
        IBrowser browser,
        IAppInfo appInfo,
        IDeviceInfo deviceInfo,
        IMessenger messenger,
        ILogger<SettingsViewModel> logger)
    {
        ArgumentNullException.ThrowIfNull(themeService);
        ArgumentNullException.ThrowIfNull(appInfo);
        ArgumentNullException.ThrowIfNull(deviceInfo);
        ArgumentNullException.ThrowIfNull(messenger);

        _themeService = themeService;
        _browser = browser;
        _logger = logger;
        Theme = themeService.Preference;
        AppVersion = $"{appInfo.VersionString} ({appInfo.BuildString})";
        DotNetVersion = Environment.Version.ToString();
        MauiVersion = InformationalVersion(typeof(MauiApp).Assembly);
        PlatformDescription = $"{deviceInfo.Platform} {deviceInfo.VersionString} · {deviceInfo.Idiom}";
        messenger.Register(this);
    }

    public static IReadOnlyList<ThemePreference> ThemeOptions { get; } = Enum.GetValues<ThemePreference>();

    [ObservableProperty]
    public partial ThemePreference Theme { get; set; }

    public string AppVersion { get; }

    public string DotNetVersion { get; }

    public string MauiVersion { get; }

    public string PlatformDescription { get; }

    /// <summary>
    /// The backend this build runs on when it isn't .NET MAUI's own: Platform.Maui.Web in the browser, or the Skia- or
    /// Impeller-drawn heads. Null on the native platforms, where the button for it is hidden.
    /// </summary>
    public static string? MauiPlatformsBackend =>
#if SKIA
        "Platform.Maui.Skia";
#elif IMPELLER
        "Platform.Maui.Impeller";
#elif WEB
        "Platform.Maui.Web";
#else
        null;
#endif

    public static bool ShowMauiPlatforms => MauiPlatformsBackend is not null;

    public static string MauiPlatformsButtonText => $"{MauiPlatformsBackend} on GitHub";

    public IReadOnlyList<LicenseNotice> Notices { get; } =
    [
        new("Inter", "SIL Open Font License 1.1", new("https://github.com/rsms/inter/blob/master/LICENSE.txt")),
        new("Cascadia Code", "SIL Open Font License 1.1", new("https://github.com/microsoft/cascadia-code/blob/main/LICENSE")),
        new("Fluent UI System Icons", "MIT License", new("https://github.com/microsoft/fluentui-system-icons/blob/main/LICENSE")),
        new("IconFont.Maui.FluentIcons", "MIT License", new("https://github.com/jfversluis/IconFont.Maui.FluentIcons")),
        new("CommunityToolkit.Mvvm", "MIT License", new("https://github.com/CommunityToolkit/dotnet/blob/main/License.md")),
        // The Full themes page: the themes and the Roboto font they embed (Inter is listed above).
        new("Platform.Maui.Themes", "MIT License", new("https://github.com/shinyorg/mauiplatforms/blob/main/LICENSE")),
        new("Roboto", "SIL Open Font License 1.1", new("https://github.com/shinyorg/mauiplatforms/blob/main/src/Platform.Maui.Themes/Fonts/Roboto-OFL.txt")),
#if SKIA
        // The Skia-drawn heads: Platform.Maui.Skia draws every control with SkiaSharp (Skia) and shapes text with
        // HarfBuzzSharp (HarfBuzz); its Map draws OpenStreetMap tiles.
        new("Platform.Maui.Skia", "MIT License", new("https://github.com/shinyorg/mauiplatforms/blob/main/LICENSE")),
        new("SkiaSharp", "MIT License", new("https://github.com/mono/SkiaSharp/blob/main/LICENSE.md")),
        new("Skia", "BSD 3-Clause License", new("https://github.com/google/skia/blob/main/LICENSE")),
        new("HarfBuzz and HarfBuzzSharp", "Old MIT License", new("https://github.com/harfbuzz/harfbuzz/blob/main/COPYING")),
        new("OpenStreetMap", "ODbL 1.0 (map data)", new("https://www.openstreetmap.org/copyright")),
#endif
#if IMPELLER
        // The Impeller-drawn heads: Platform.Maui.Impeller draws with Flutter's Impeller renderer, shapes text with
        // HarfBuzzSharp (HarfBuzz) and clips paths with Clipper2; its Map draws OpenStreetMap tiles.
        new("Platform.Maui.Impeller", "MIT License", new("https://github.com/shinyorg/mauiplatforms/blob/main/LICENSE")),
        new("Impeller (Flutter)", "BSD 3-Clause License", new("https://github.com/flutter/flutter/blob/master/LICENSE")),
        new("HarfBuzz and HarfBuzzSharp", "Old MIT License", new("https://github.com/harfbuzz/harfbuzz/blob/main/COPYING")),
        new("Clipper2", "Boost Software License 1.0", new("https://github.com/AngusJohnson/Clipper2/blob/main/LICENSE")),
        new("OpenStreetMap", "ODbL 1.0 (map data)", new("https://www.openstreetmap.org/copyright")),
#endif
#if MACOS
        // The native macOS head (AppKit), on the .NET MAUI macOS backend from maui-labs.
        new(".NET MAUI Labs (macOS)", "MIT License", new("https://github.com/dotnet/maui-labs/blob/main/LICENSE")),
#endif
#if LINUX_GTK
        // The Linux head, on the .NET MAUI GTK4 backend from maui-labs.
        new(".NET MAUI Labs (Linux GTK4)", "MIT License", new("https://github.com/dotnet/maui-labs/blob/main/LICENSE")),
        new("GTK 4", "LGPL 2.1 or later", new("https://gitlab.gnome.org/GNOME/gtk/-/blob/main/COPYING")),
#endif
#if WEB
        // The browser build runs on the Platform.Maui.Web backend, whose Map handler draws with Leaflet.
        new("Platform.Maui.Web", "MIT License", new("https://github.com/shinyorg/mauiplatforms/blob/main/LICENSE")),
        new("Leaflet", "BSD 2-Clause License", new("https://github.com/Leaflet/Leaflet/blob/main/LICENSE")),
        new("Leaflet.markercluster", "MIT License", new("https://github.com/Leaflet/Leaflet.markercluster/blob/main/MIT-LICENCE.txt")),
#endif
    ];

    /// <summary>Keeps the radio buttons in sync when the theme changes from the menu bar or another window.</summary>
    public void Receive(ThemePreferenceChangedMessage message) => Theme = message.Preference;

    partial void OnThemeChanged(ThemePreference value) => _themeService.Preference = value;

    [RelayCommand]
    private Task OpenRepositoryAsync() => OpenAsync(RepositoryUrl);

    [RelayCommand]
    private Task OpenMauiPlatformsAsync() => OpenAsync(MauiPlatformsUrl);

    [RelayCommand]
    private Task ReportIssueAsync() => OpenAsync($"{RepositoryUrl}/issues/new");

    [RelayCommand]
    private Task OpenPrivacyPolicyAsync() => OpenAsync($"{RepositoryUrl}/blob/main/docs/privacy.md");

    [RelayCommand]
    private Task OpenNoticeAsync(LicenseNotice notice) => _browser.OpenOrLogAsync(notice.Url, _logger);

    private Task OpenAsync(string url) => _browser.OpenOrLogAsync(new Uri(url), _logger);

    private static string InformationalVersion(Assembly assembly)
    {
        var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? assembly.GetName().Version?.ToString()
            ?? "unknown";
        var metadataStart = version.IndexOf('+', StringComparison.Ordinal);
        return metadataStart > 0 ? version[..metadataStart] : version;
    }
}
