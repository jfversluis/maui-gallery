using System.Collections.Specialized;
using System.ComponentModel;
using AppKit;
using Foundation;
using ObjCRuntime;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend (dotnet/maui-labs, platforms/MacOS) only builds the macOS menu bar from a
// ContentPage's own MenuBarItems, once, when the page's handler is created. It leaves out Shell.MenuBarItems (the
// gallery's File, View, Go and Help menus), never updates the menu bar for later changes (text, IsEnabled, added
// menus), a page shown again or another window becoming key, runs each item's Command twice (directly and again
// through Clicked), ignores IsEnabled, adds ⌘ to every shortcut, puts its Edit and Window menus after Help, and replaces
// rather than extends Edit or Window when a page has a menu of that name. This builds the menu bar the way .NET MAUI
// does on Mac Catalyst instead: the key window's Shell menus and its current page's, by Priority, rebuilt whenever any
// of them changes. Remove it once the backend tracks the menu bar itself.
internal static class MenuBarSync
{
    private static readonly List<Action> Unsubscribers = [];
    private static bool _pending;

    public static MauiAppBuilder SyncMenuBar(this MauiAppBuilder builder)
    {
        // The backend replaces the menu bar with the page's menus when its handler is created; rebuild after it.
        ContentPageHandler.Mapper.AppendToMapping(nameof(ContentPage.MenuBarItems), (_, _) => Schedule());
        NSNotificationCenter.DefaultCenter.AddObserver(NSWindow.DidBecomeKeyNotification, _ => Schedule());

        // Closing the last window makes no other window key, but its page's menus have to go.
        NSNotificationCenter.DefaultCenter.AddObserver(NSWindow.WillCloseNotification, _ => Schedule());
        return builder;
    }

    /// <summary>Rebuilds the menu bar once the current run loop pass is done, however many changes it saw.</summary>
    private static void Schedule()
    {
        if (_pending)
        {
            return;
        }

        _pending = true;
        NSApplication.SharedApplication.BeginInvokeOnMainThread(() =>
        {
            _pending = false;
            Rebuild();
        });
    }

    private static void Rebuild()
    {
        foreach (var unsubscribe in Unsubscribers)
        {
            unsubscribe();
        }

        Unsubscribers.Clear();

        if (KeyWindow()?.Page is not { } root)
        {
            // No windows left: only the backend's own menus, which don't refer to a closed page.
            MenuBarManager.UpdateMenuBar(null);
            return;
        }

        var sources = new List<Page> { root };
        if (root is Shell shell)
        {
            shell.Navigated += OnNavigated;
            Unsubscribers.Add(() => shell.Navigated -= OnNavigated);
            if (shell.CurrentPage is { } page)
            {
                sources.Add(page);
            }
        }
        else if (root is NavigationPage { CurrentPage: { } current })
        {
            sources.Add(current);
        }

        foreach (var source in sources)
        {
            Observe(source.MenuBarItems);
        }

        // .NET MAUI orders the menus by Priority, keeping the order they're declared in otherwise.
        var menus = sources.SelectMany(source => source.MenuBarItems).OrderBy(menu => menu.Priority).ToList();

        // Only the backend's own menus: the app menu, then Edit and Window unless the app turned them off.
        MenuBarManager.UpdateMenuBar(null);
        var mainMenu = NSApplication.SharedApplication.MainMenu!;
        var appMenu = mainMenu.ItemAt(0)!;
        var window = Enumerable.Range(1, (int)mainMenu.Count - 1).Select(i => mainMenu.ItemAt(i)!)
            .FirstOrDefault(item => item.Submenu is { } submenu && ReferenceEquals(submenu, NSApplication.SharedApplication.WindowsMenu));
        var edit = Enumerable.Range(1, (int)mainMenu.Count - 1).Select(i => mainMenu.ItemAt(i)!)
            .FirstOrDefault(item => !ReferenceEquals(item, window));

        var topLevel = new List<NSMenuItem>();
        foreach (var menu in menus)
        {
            Observe(menu);
            var standard = IsNamed(menu, "Edit") ? edit : IsNamed(menu, "Window") ? window : null;
            if (standard?.Submenu is { } standardMenu)
            {
                // Like Mac Catalyst, a menu named after a standard menu adds its items to it.
                standardMenu.AddItem(NSMenuItem.SeparatorItem);
                NativeMenuBuilder.AddItems(standardMenu, menu, Observe);
                continue;
            }

            var item = new NSMenuItem(menu.Text ?? string.Empty) { Enabled = menu.IsEnabled };
            item.Submenu = NativeMenuBuilder.CreateMenu(menu.Text, menu, Observe);
            topLevel.Add(item);
        }

        // Every Mac app closes its window with ⌘W, from the File menu; the backend's menus don't have it.
        var file = topLevel.Find(item => IsTitled(item, "File"))?.Submenu ?? window?.Submenu;
        file?.InsertItem(new NSMenuItem("Close", new Selector("performClose:"), "w") { KeyEquivalentModifierMask = NSEventModifierMask.CommandKeyMask }, file.Count);

        // Where macOS apps have them: Edit after File, and Window before Help.
        if (edit is not null)
        {
            topLevel.Insert(topLevel.FindIndex(item => IsTitled(item, "File")) + 1, edit);
        }

        if (window is not null)
        {
            var help = topLevel.FindIndex(item => IsTitled(item, "Help"));
            topLevel.Insert(help >= 0 ? help : topLevel.Count, window);
        }

        mainMenu.RemoveAllItems();
        mainMenu.AddItem(appMenu);
        foreach (var item in topLevel)
        {
            mainMenu.AddItem(item);
        }

    }


    private static bool IsNamed(MenuBarItem menu, string name) =>
        string.Equals(menu.Text, name, StringComparison.OrdinalIgnoreCase);

    private static bool IsTitled(NSMenuItem item, string name) =>
        string.Equals(item.Title, name, StringComparison.OrdinalIgnoreCase);

    private static Window? KeyWindow()
    {
        // A window that's closing is still in the list for a moment, but no longer visible.
        var windows = (Application.Current?.Windows ?? []).Where(window => window.Handler?.PlatformView is NSWindow { IsVisible: true }).ToList();
        var keyWindow = NSApplication.SharedApplication.KeyWindow;
        return windows.FirstOrDefault(window => ReferenceEquals(window.Handler?.PlatformView, keyWindow))
            ?? (windows.Count > 0 ? windows[0] : null);
    }

    private static void Observe(object source)
    {
        if (source is INotifyPropertyChanged properties)
        {
            properties.PropertyChanged += OnPropertyChanged;
            Unsubscribers.Add(() => properties.PropertyChanged -= OnPropertyChanged);
        }

        if (source is INotifyCollectionChanged collection)
        {
            collection.CollectionChanged += OnCollectionChanged;
            Unsubscribers.Add(() => collection.CollectionChanged -= OnCollectionChanged);
        }
    }

    private static void OnNavigated(object? sender, ShellNavigatedEventArgs e) => Schedule();

    private static void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) => Schedule();

    private static void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => Schedule();
}
