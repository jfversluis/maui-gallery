using System.Runtime.CompilerServices;
using AppKit;
using Foundation;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

/// <summary>
/// Reports each window's AppKit frame to its .NET MAUI <see cref="Window"/>.
/// </summary>
// TODO(maui-bug): the AppKit backend's WindowHandler (dotnet/maui-labs, platforms/MacOS) never calls
// IWindow.FrameChanged, so Window.Width and Height stay NaN and Window.SizeChanged never fires. Without it AppShell
// never swaps the tabs for the sidebar and WindowSizeStates never applies the Compact/Medium/Expanded states (page
// padding, hero and grid layouts). Remove this once the backend reports the frame itself.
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
        return builder;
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

            // AppKit puts the origin at the bottom left of the screen, .NET MAUI at the top left. This converts it the
            // way the backend's MapPosition converts it back, so a position set in .NET MAUI reads back the same.
            var screenHeight = (_nativeWindow.Screen ?? NSScreen.MainScreen)?.Frame.Height ?? frame.Y + frame.Height;
            window.FrameChanged(new Rect(frame.X, screenHeight - frame.Y - frame.Height, frame.Width, frame.Height));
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
