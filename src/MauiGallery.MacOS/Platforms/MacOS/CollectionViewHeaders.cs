using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's CollectionViewHandler (dotnet/maui-labs, platforms/MacOS) hosts a Header or
// Footer view in a ContentView whose BindingContext is that view itself, so the view's bindings resolve against the
// view instead of the CollectionView's BindingContext: the All controls subtitle and the search results title stayed
// empty. Giving the view the CollectionView's BindingContext explicitly keeps it from inheriting the wrong one. Remove
// this once the backend parents header and footer views to the CollectionView.
internal static class CollectionViewHeaders
{
    public static MauiAppBuilder BindCollectionViewHeaders(this MauiAppBuilder builder)
    {
        CollectionViewHandler.Mapper.AppendToMapping(nameof(StructuredItemsView.Header), (_, view) => Track(view));
        CollectionViewHandler.Mapper.AppendToMapping(nameof(StructuredItemsView.Footer), (_, view) => Track(view));
        return builder;
    }

    private static void Track(CollectionView view)
    {
        view.BindingContextChanged -= OnBindingContextChanged;
        view.BindingContextChanged += OnBindingContextChanged;
        Apply(view);
    }

    private static void OnBindingContextChanged(object? sender, EventArgs e)
    {
        if (sender is CollectionView view)
        {
            Apply(view);
        }
    }

    private static void Apply(CollectionView view)
    {
        foreach (var content in new[] { view.Header, view.Footer })
        {
            if (content is View headerView)
            {
                headerView.BindingContext = view.BindingContext;
            }
        }
    }
}
