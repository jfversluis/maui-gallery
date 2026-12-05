using System.Runtime.CompilerServices;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's CollectionViewHandler (dotnet/maui-labs, platforms/MacOS) shows a selection by
// tinting the item's layer and never moves the item template's root to the Selected visual state, so a template that
// styles its own selection (the VisualStateManager page) showed nothing, and a SelectedItem set from code wasn't shown
// at all. Like the other backends, this moves each realized item between the Normal and Selected states, and lets a
// template that has a Selected state replace the backend's tint. Remove this once the backend does it.
internal static class CollectionViewSelection
{
    private static readonly ConditionalWeakTable<CollectionView, object> Tracked = [];

    // Whether each realized item was last shown selected, so only a change moves it between states.
    private static readonly ConditionalWeakTable<VisualElement, StrongBox<bool>> Shown = [];

    public static MauiAppBuilder ShowSelectionStates(this MauiAppBuilder builder)
    {
        CollectionViewHandler.Mapper.AppendToMapping(nameof(SelectableItemsView.SelectedItem), (_, view) => Track(view));
        CollectionViewHandler.Mapper.AppendToMapping(nameof(SelectableItemsView.SelectedItems), (_, view) => Track(view));
        CollectionViewHandler.Mapper.AppendToMapping(nameof(ItemsView.ItemsSource), (_, view) => Track(view));
        return builder;
    }

    private static void Track(CollectionView view)
    {
        if (!Tracked.TryGetValue(view, out _))
        {
            Tracked.Add(view, new object());
            view.ChildAdded += (_, e) => Update(view, e.Element);
            view.SelectionChanged += (_, _) => UpdateAll(view);
        }

        UpdateAll(view);
    }

    private static void UpdateAll(CollectionView view)
    {
        foreach (var child in ((IVisualTreeElement)view).GetVisualChildren().OfType<Element>().ToArray())
        {
            Update(view, child);
        }
    }

    private static void Update(CollectionView view, Element element)
    {
        if (element is not VisualElement item)
        {
            return;
        }

        var selected = view.SelectionMode switch
        {
            SelectionMode.Single => view.SelectedItem is { } selectedItem && Equals(selectedItem, item.BindingContext),
            SelectionMode.Multiple => view.SelectedItems?.Contains(item.BindingContext) == true,
            _ => false,
        };
        // The backend tints a clicked item after raising the selection, and again when it's clicked while already
        // selected (which raises nothing), so a template that styles its own selection gets its background back after
        // every click.
        if (HasSelectedState(item))
        {
            RestoreBackground(item);
            if (item.Handler?.PlatformView is AppKit.NSView native &&
                native.GestureRecognizers?.OfType<RestoreBackgroundRecognizer>().Any() != true)
            {
                native.AddGestureRecognizer(new RestoreBackgroundRecognizer(item));
            }
        }

        // An item that was never selected keeps whatever state it's in, such as Disabled.
        var shown = Shown.GetValue(item, _ => new StrongBox<bool>(false));
        if (shown.Value == selected)
        {
            return;
        }

        shown.Value = selected;
        VisualStateManager.GoToState(item, selected ? VisualStateManager.CommonStates.Selected : VisualStateManager.CommonStates.Normal);
    }

    private static void RestoreBackground(VisualElement item) =>
        item.Dispatcher.Dispatch(() => item.Handler?.UpdateValue(nameof(IView.Background)));

    /// <summary>Restores a templated item's background after the backend's click recognizer tints it.</summary>
    private sealed class RestoreBackgroundRecognizer : AppKit.NSClickGestureRecognizer
    {
        public RestoreBackgroundRecognizer(VisualElement item)
            : base(() => RestoreBackground(item))
        {
            // Recognized together with the backend's own click recognizer, which selects the item.
            ShouldRecognizeSimultaneously = (_, _) => true;
        }
    }

    private static bool HasSelectedState(VisualElement item) =>
        VisualStateManager.GetVisualStateGroups(item).Any(group =>
            group.States.Any(state => state.Name == VisualStateManager.CommonStates.Selected));
}
