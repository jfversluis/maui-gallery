using Android.App;
using Android.OS;
using MauiGallery.Services;
using Microsoft.Maui.Platform.Impeller.Android;

namespace MauiGallery;

/// <summary>
/// The gallery on Android, drawn by Impeller. The test hooks (<see cref="ImpellerGalleryHooks"/>) come as intent extras, e.g.
/// <c>adb shell am start -n com.jfversluis.mauigallery.impeller/mauigallery.ImpellerMainActivity -e IMPELLER_PAGE button -e IMPELLER_SNAPSHOT button.png</c>;
/// relative paths are in the app's files folder (<c>adb exec-out run-as com.jfversluis.mauigallery.impeller cat files/button.png</c>).
/// </summary>
[Activity(Label = "MAUI Gallery Impeller", MainLauncher = true, Exported = true, Name = "mauigallery.ImpellerMainActivity",
    Theme = "@style/Maui.SplashTheme", ConfigurationChanges = HandledConfigurationChanges)]
public sealed class ImpellerMainActivity : ImpellerActivity
{
    private static readonly string[] HookNames = ["IMPELLER_PAGE", "IMPELLER_SNAPSHOT", "IMPELLER_TOUR", "IMPELLER_TOUR_IDS"];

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
            .UseMauiAppImpellerAndroid(MauiProgram.CreateApp)
            .ConfigureGallery(new ImpellerPlatformNotes(ImpellerAndroidPlatformNotes.Notes, ImpellerAndroidPlatformNotes.LeftOut));

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }

    protected override void OnMauiStarted() => ImpellerGalleryHooks.Run(FilesDir!.AbsolutePath, FinishAndRemoveTask);
}
