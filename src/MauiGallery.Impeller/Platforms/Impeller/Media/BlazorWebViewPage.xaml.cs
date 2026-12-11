using MauiGallery.Features.Samples;

namespace MauiGallery.Features.Media;

/// <summary>The Impeller heads' BlazorWebView page: the backend has no BlazorWebView handler yet, so it explains that.</summary>
public sealed partial class BlazorWebViewPage : SamplePage
{
    public BlazorWebViewPage(SamplePageServices services)
        : base(services) => InitializeComponent();

    private async void OnDocsClicked(object? sender, EventArgs e) =>
        await Browser.Default.OpenAsync(new Uri("https://learn.microsoft.com/dotnet/maui/user-interface/controls/blazorwebview"));
}
