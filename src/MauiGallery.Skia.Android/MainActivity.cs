using Android.App;
using Android.OS;
using MauiGallery.Services;
using Microsoft.Maui.Platform.Skia.Android;

namespace MauiGallery;

/// <summary>
/// The gallery on Android, drawn by Skia. The test hooks (<see cref="SkiaGalleryHooks"/>) come as intent extras, e.g.
/// <c>adb shell am start -n com.jfversluis.mauigallery.skia/mauigallery.SkiaMainActivity -e SKIA_PAGE button -e SKIA_SNAPSHOT button.png</c>;
/// relative paths are in the app's files folder (<c>adb exec-out run-as com.jfversluis.mauigallery.skia cat files/button.png</c>).
/// </summary>
[Activity(Label = "MAUI Gallery Skia", MainLauncher = true, Exported = true, Name = "mauigallery.SkiaMainActivity",
    Theme = "@style/Maui.SplashTheme", ConfigurationChanges = HandledConfigurationChanges)]
public sealed class SkiaMainActivity : SkiaActivity
{
    private static readonly string[] HookNames = ["SKIA_PAGE", "SKIA_SNAPSHOT", "SKIA_TOUR", "SKIA_TOUR_IDS"];

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        // The hooks read environment variables; an intent extra can't set one.
        foreach (var name in HookNames.Where(n => Intent?.GetStringExtra(n) is { Length: > 0 }))
        {
            System.Environment.SetEnvironmentVariable(name, Intent!.GetStringExtra(name));
        }

        base.OnCreate(savedInstanceState);
    }

    protected override MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            // The Android host: one SurfaceView drawn with OpenGL ES per activity. Essentials are .NET MAUI's own Android ones.
            .UseMauiAppSkiaAndroid(MauiProgram.CreateApp)
            .ConfigureGallery(new SkiaPlatformNotes(SkiaAndroidPlatformNotes.Notes, SkiaAndroidPlatformNotes.LeftOut));

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    protected override void OnMauiStarted() => SkiaGalleryHooks.Run(FilesDir!.AbsolutePath, FinishAndRemoveTask);
}
