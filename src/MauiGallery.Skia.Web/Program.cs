using MauiGallery.Services;
using Microsoft.Maui.Essentials.Skia.Web;
using Microsoft.Maui.Platform.Skia.Web;

namespace MauiGallery;

public sealed class GallerySkiaWebApp : WebSkiaApplication
{
    protected override MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            // The browser host draws the app into one canvas; its Essentials are the browser's.
            .UseMauiAppSkiaWeb(MauiProgram.CreateApp)
            .UseSkiaWebEssentials()
            .ConfigureGallery(new SkiaPlatformNotes(SkiaWebPlatformNotes.Notes));

        var app = builder.Build();
        PageLoadTrace.Mark("services");
        return app;
    }
}

public static class Program
{
    public static async Task Main()
    {
        try
        {
            await new GallerySkiaWebApp().RunAsync();
        }
        catch (Exception ex)
        {
            // The browser console otherwise shows only the message, without the .NET stack.
            await Console.Error.WriteLineAsync(ex.ToString());
            throw;
        }
    }
}
