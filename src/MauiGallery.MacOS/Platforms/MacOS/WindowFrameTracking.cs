using System.Runtime.CompilerServices;
using AppKit;
using CoreGraphics;
using Foundation;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

/// <summary>
/// Reports each window's AppKit frame to its .NET MAUI <see cref="Window"/>.
/// </summary>
// TODO(maui-bug): the AppKit backend's WindowHandler (dotnet/maui-labs, platforms/MacOS) never calls
// IWindow.FrameChanged, so Window.Width and Height stay NaN and Window.SizeChanged never fires. Without it AppShell
// never swaps the tabs for the sidebar and WindowSizeStates never applies the Compact/Medium/Expanded states (page
// padding, hero and grid layouts). Its X and Y mapping also measures from the window's current screen instead of the
// primary one. Remove this once the backend reports the frame itself and converts positions from the primary screen.
internal static class WindowFrameTracking
{
    private static readonly ConditionalWeakTable<NSWindow, Tracker> Trackers = [];

    public static MauiAppBuilder TrackWindowFrames(this MauiAppBuilder builder)
    {
        // Content is mapped once the native window exists, and again if a window gets new content.
        WindowHandler.Mapper.AppendToMapping(nameof(IWindow.Content), (handler, window) =>
        {
            if (handler.PlatformView is { } nativeWindow)
            {
                Trackers.GetValue(nativeWindow, _ => new Tracker(nativeWindow, window)).Report();
            }
        });

        // The backend measures Y from the top of the window's current screen, so a window dragged onto a screen of
        // another height would report a vertical jump. .NET MAUI measures from the top of the primary screen.
        WindowHandler.Mapper.ReplaceMapping<IWindow, WindowHandler>(nameof(IWindow.X), MapPosition);
        WindowHandler.Mapper.ReplaceMapping<IWindow, WindowHandler>(nameof(IWindow.Y), MapPosition);
        return builder;
    }

    /// <summary>The height AppKit's bottom-left screen coordinates are flipped against: the primary screen's.</summary>
    private static nfloat PrimaryScreenHeight(NSWindow nativeWindow) =>
        (NSScreen.Screens.FirstOrDefault() ?? nativeWindow.Screen ?? NSScreen.MainScreen)?.Frame.Height
            ?? nativeWindow.Frame.Y + nativeWindow.Frame.Height;

    private static void MapPosition(WindowHandler handler, IWindow window)
    {
        if (handler.PlatformView is not { } nativeWindow || double.IsNaN(window.X) || double.IsNaN(window.Y))
        {
            return;
        }

        var frame = nativeWindow.Frame;
        nativeWindow.SetFrameOrigin(new CGPoint(window.X, PrimaryScreenHeight(nativeWindow) - window.Y - frame.Height));
    }

    /// <summary>Follows one native window's moves and resizes until it closes.</summary>
    private sealed class Tracker
    {
        private readonly NSWindow _nativeWindow;
        private readonly WeakReference<IWindow> _window;
        private readonly NSObject[] _observers;
        private bool _created;

        public Tracker(NSWindow nativeWindow, IWindow window)
        {
            _nativeWindow = nativeWindow;
            _window = new WeakReference<IWindow>(window);

            var center = NSNotificationCenter.DefaultCenter;
            _observers =
            [
                center.AddObserver(NSWindow.DidResizeNotification, _ => Report(), nativeWindow),
                center.AddObserver(NSWindow.DidMoveNotification, _ => Report(), nativeWindow),
                center.AddObserver(NSWindow.WillCloseNotification, _ => Stop(), nativeWindow),
            ];

            // The handler maps Content before the window's own Width, Height, X and Y. Reporting the native frame
            // before those are applied would overwrite them, so the first report waits until the window is created.
            if (window is Window controlsWindow)
            {
                controlsWindow.Created += OnCreated;
            }
            else
            {
                _created = true;
            }

            void OnCreated(object? sender, EventArgs e)
            {
                ((Window)sender!).Created -= OnCreated;
                _created = true;
                Report();
            }
        }

        public void Report()
        {
            var frame = _nativeWindow.Frame;
            if (!_created || frame.Width <= 0 || frame.Height <= 0 || !_window.TryGetTarget(out var window))
            {
                return;
            }

            // AppKit puts the origin at the bottom left of the primary screen, .NET MAUI at its top left.
            window.FrameChanged(new Rect(frame.X, PrimaryScreenHeight(_nativeWindow) - frame.Y - frame.Height, frame.Width, frame.Height));
        }

        private void Stop()
        {
            NSNotificationCenter.DefaultCenter.RemoveObservers(_observers);
            foreach (var observer in _observers)
            {
                observer.Dispose();
            }
        }
    }
}
