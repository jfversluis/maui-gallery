using MauiGallery.Services;
using Microsoft.Maui.Essentials.Impeller.Web;
using Microsoft.Maui.Platform.Impeller.Web;

namespace MauiGallery;

public sealed class GalleryImpellerWebApp : WebImpellerApplication
{
    protected override MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            // The browser host draws the app into one canvas with Impeller on WebGL2; its Essentials are the browser's.
            .UseMauiAppImpellerWeb(MauiProgram.CreateApp)
            .UseImpellerWebEssentials()
            .ConfigureGallery(new ImpellerPlatformNotes(ImpellerWebPlatformNotes.Notes));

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
            await new GalleryImpellerWebApp().RunAsync();
        }
        catch (Exception ex)
        {
            // The browser console otherwise shows only the message, without the .NET stack.
            await Console.Error.WriteLineAsync(ex.ToString());
            throw;
        }
    }
}
