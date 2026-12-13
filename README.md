![.NET MAUI Gallery running on a Mac, a Windows PC, an Android phone and an iPhone, showing the home page and the Button sample](.github/assets/readme-hero.png)

<h1 align="center">.NET MAUI Gallery</h1>
<p align="center">
  <strong>Browse .NET MAUI controls, APIs and patterns, run them on your device, and copy the code into your own app.</strong>
</p>
<p align="center">
  <a href="https://github.com/jfversluis/maui-gallery/actions/workflows/ci.yml"><img src="https://github.com/jfversluis/maui-gallery/actions/workflows/ci.yml/badge.svg" alt="CI status" /></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-512BD4" alt="MIT license" /></a>
</p>

New to .NET MAUI? The .NET MAUI Gallery is a hands-on tour of the framework: more than 100 interactive pages that
show what it can do, running on your phone, tablet or computer. Try a control, change its options, see the XAML and
C# update, and copy the code into your app.

Samples render with each platform's **own native controls**. The same `<Switch />` becomes a `UISwitch` on iOS and
macOS, a `SwitchCompat` on Android and a `ToggleSwitch` on Windows, and the gallery shows you which one. Preview
versions run the same pages [in a web browser, on Linux and on native macOS](#preview-platforms), where that
`<Switch />` is an HTML switch, a `GtkSwitch` and an `NSSwitch`.

> [!NOTE]
> The .NET MAUI Gallery isn't in the app stores yet. Until then, you can
> [build and run it from source](#build-and-run-from-source), or
> **[try it in your browser](https://gallery.dotnetmaui.com)**.

## Features

- **Interactive samples.** Controls, layouts, dialogs, menus, collections, media, graphics and more, each with
  several examples, from the basics to real-world scenarios.
- **Options you can change.** Adjust text, colors, sizes and modes, and watch the control respond.
- **Code that follows along.** XAML and C# tabs update with the options you change, with syntax highlighting and a
  copy button.
- **Native by design.** A badge shows the platform control behind a sample (`UIButton`, `MaterialButton`, `Button`).
  Switch a sample between the platform's **Default** look and a **Styled** version, or flip it to right-to-left.
  Selected control pages show the same sample captured on iOS, Android, macOS and Windows, side by side.
- **Beyond controls.** Data binding, styles, triggers, animations, gestures, accessibility, Shell navigation,
  multiple windows, deep links, HybridWebView, Blazor Hybrid, handlers and platform code.
- **Device and system APIs.** Sensors, location, battery, connectivity, clipboard, sharing, text-to-speech, file
  and media pickers and secure storage, with permission requests done right.
- **At home on every device.** Tabs on phones, foldables and portrait tablets, a sidebar on landscape tablets. On macOS and
  Windows, a sidebar that adapts as you resize, a menu bar, keyboard shortcuts and multiple windows. Search with <kbd>⌘</kbd>+<kbd>K</kbd> on macOS or
  <kbd>Ctrl</kbd>+<kbd>K</kbd> on Windows, and keep favorites. Light and dark themes everywhere.
- **Design guidance.** Pages on color, typography, iconography, spacing, shape and responsive design explain the
  design system behind the app.

<p align="center">
  <img src=".github/assets/same-code-every-platform.png" alt="The same Switch captured on four platforms: a UISwitch on iOS and macOS, a SwitchCompat on Android and a ToggleSwitch on Windows" width="900" />
</p>

## Supported platforms

| Platform | Minimum version |
| --- | --- |
| iOS and iPadOS | 15 |
| macOS (Mac Catalyst) | macOS 14 Sonoma |
| Android | 7.0 (API 24) |
| Windows | Windows 10 version 1809 |
| Web browsers (preview) | Current Chrome, Edge, Firefox and Safari |
| Linux (preview) | GTK 4.14 or later; WebKitGTK 6.0 for WebView and BlazorWebView |
| macOS, native AppKit (preview) | macOS 14 Sonoma |
| Skia-drawn: web browsers and macOS (preview) | Chrome or Edge with WebGPU (WebGL2 elsewhere); macOS 14 Sonoma |
| Impeller-drawn: web browsers and macOS (preview) | Browsers with WebGL2; macOS 14 Sonoma |
| Skia-drawn: iOS, Android, Windows and Linux (preview) | iOS 15; Android 8.0 (API 26); Windows 10; GTK 4.14 or later with OpenGL (ES) |
| Impeller-drawn: iOS, Android, Windows and Linux (preview) | iOS 15; Android 8.0 (API 26); Windows 10; GTK 4.14 or later with OpenGL ES |

### Preview platforms

The preview versions run the gallery's shared pages on a different .NET MAUI backend. The browser is one more target
framework of the app (`net11.0-browser`); Linux and native macOS are separate app projects. The backends are new, so
pages that work differently on one of them say what's missing and why.

- **Web browsers** (`net11.0-browser` in `src/MauiGallery`): the pages run on WebAssembly through the community
  [Platform.Maui.Web](https://github.com/shinyorg/mauiplatforms) backend, which renders each control as an HTML element
  (a `<Switch />` is an `<input type="checkbox" role="switch">`). BlazorWebView needs a native web view, and the
  Permissions and File picker samples use APIs that .NET MAUI's platform-neutral build doesn't implement yet, so those
  pages explain that instead. Each push to `main` publishes it to
  [GitHub Pages](https://gallery.dotnetmaui.com), with the Skia-drawn web version under
  [`/skia/`](https://gallery.dotnetmaui.com/skia/) and the Impeller-drawn one under
  [`/impeller/`](https://gallery.dotnetmaui.com/impeller/); the "Rendered with" switch at the top of each page moves
  between the three. Link previews reuse the README hero, published as
  `social-preview.png`; their Open Graph and Twitter/X metadata lives in
  `src/MauiGallery/Platforms/Browser/wwwroot/index.html`.
- **Linux** (`src/MauiGallery.Linux`): the pages run on GTK4 through the
  [Linux.Gtk4](https://github.com/dotnet/maui-labs/tree/main/platforms/Linux.Gtk4) backend from .NET MAUI Labs, which
  renders each control as a GTK widget (a `<Switch />` is a `GtkSwitch`), and WebView and BlazorWebView as WebKitGTK.
  The backend is experimental: pages that differ on Linux say what's missing and why.
- **macOS, native AppKit** (`src/MauiGallery.MacOS`): the pages run on AppKit through the
  [.NET MAUI macOS backend](https://github.com/dotnet/maui-labs/tree/main/platforms/MacOS) from .NET MAUI Labs. A
  `<Switch />` is an `NSSwitch` and menus are real `NSMenu`s, where the Mac Catalyst version uses the iPad's UIKit
  controls. The backend is in preview: pages that it doesn't fully support say what's missing, and the HybridWebView
  and Map pages explain why they can't run there yet. The sidebar is AppKit's own source list with the main sections.
- **Skia-drawn, web and macOS** (`src/MauiGallery.Skia.Web`, `src/MauiGallery.Skia.MacOS`): the pages run on the
  community [Platform.Maui.Skia](https://shinylib.net/mauiplatforms/skia/) backend, which draws the whole UI itself
  instead of using native controls: each window is one GPU surface (WebGPU in the browser, falling back to WebGL2, and
  Metal on macOS), so a `<Switch />` looks the same everywhere. Both heads reference `src/MauiGallery.Skia`, which
  links the shared pages and holds the few platform-specific pieces (native views, the native calendar). BlazorWebView
  has no Skia handler yet, so that page explains it.
- **Impeller-drawn, web and macOS** (`src/MauiGallery.Impeller.Web`, `src/MauiGallery.Impeller.MacOS`): the same pages
  drawn by Flutter's Impeller renderer through the community
  [Platform.Maui.Impeller](https://github.com/shinyorg/mauiplatforms/tree/main/docs/impeller) backend (WebGL2 in the
  browser, Metal on macOS), set up like the Skia heads around `src/MauiGallery.Impeller`. WebView and HybridWebView work
  (an iframe over the canvas in the browser) and the Map is drawn from OpenStreetMap tiles; BlazorWebView has no
  Impeller handler yet, so that page explains it.
- **Skia- and Impeller-drawn, on devices** (`src/MauiGallery.Skia.iOS`, `.Skia.Android`, `.Skia.Windows`,
  `.Skia.Linux`, and the same four for `src/MauiGallery.Impeller`): the drawn backends on iPhone and iPad (Metal),
  Android (OpenGL ES), Windows (Win32: Direct3D 12 for Skia, OpenGL ES on ANGLE for Impeller) and Linux (GTK 4 with
  OpenGL ES). They're thin heads around the same `src/MauiGallery.Skia` and `src/MauiGallery.Impeller` libraries as
  the web and macOS versions, and install next to the native gallery (their own app ids). On iOS and Android they keep
  .NET MAUI's own Essentials. The Windows heads are plain `net11.0-windows` programs (no Windows App SDK) and, like the
  Linux ones, build on any OS. Neither backend can show web views on Linux yet, nor Impeller on Windows, so those pages
  say so.

## Build and run from source

### 1. Set up your environment

- The [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), 11.0.100 or later.
- For iOS and macOS: a Mac with Xcode 27.2.
- For Android: a JDK (21 recommended) and the Android SDK, plus an emulator or a device.
- For Windows: a Windows PC.
- For Linux: GTK 4 and WebKitGTK 6.0, for example `sudo apt install libgtk-4-1 libwebkitgtk-6.0-4` on Ubuntu 24.04.
  The Skia- and Impeller-drawn Linux versions need GTK 4.14 or later and an OpenGL (ES) driver instead
  (`sudo apt install libgtk-4-1 libgl1-mesa-dri libegl1`); Mesa's software renderer works without a GPU.

The [.NET MAUI installation guide](https://learn.microsoft.com/dotnet/maui/get-started/installation) walks you through
each of these. To use an IDE, install [Visual Studio 2026](https://visualstudio.microsoft.com/) on Windows, or
[Visual Studio Code](https://code.visualstudio.com/) with the
[.NET MAUI extension](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.dotnet-maui).

### 2. Clone the repository and install the workloads

```bash
git clone https://github.com/jfversluis/maui-gallery.git
cd maui-gallery
dotnet workload restore src/MauiGallery
```

`dotnet workload restore` installs the workloads this project needs. If .NET is installed system-wide on macOS or
Linux, run it with `sudo`.

### 3. Build and run

| Platform | Build on | Command |
| --- | --- | --- |
| macOS (Mac Catalyst) | macOS | `dotnet run --project src/MauiGallery -f net11.0-maccatalyst` |
| iOS simulator | macOS | `dotnet run --project src/MauiGallery -f net11.0-ios` |
| Android emulator or device | macOS, Windows or Linux | `dotnet run --project src/MauiGallery -f net11.0-android` |
| Windows | Windows | `dotnet run --project src/MauiGallery -f net11.0-windows10.0.19041.0` |
| Web browser (preview) | macOS, Windows or Linux | `dotnet run --project src/MauiGallery -f net11.0-browser --launch-profile Browser` |
| Linux, GTK4 (preview) | Linux (builds anywhere) | `dotnet run --project src/MauiGallery.Linux` |
| macOS, native AppKit (preview) | macOS | `dotnet run --project src/MauiGallery.MacOS` |
| macOS, Skia-drawn (preview) | macOS | `dotnet run --project src/MauiGallery.Skia.MacOS` |
| Web browser, Skia-drawn (preview) | macOS, Windows or Linux | see below |
| macOS, Impeller-drawn (preview) | macOS | `dotnet run --project src/MauiGallery.Impeller.MacOS` |
| Web browser, Impeller-drawn (preview) | macOS, Windows or Linux | see below |
| iOS simulator, Skia- or Impeller-drawn (preview) | macOS | `dotnet run --project src/MauiGallery.Skia.iOS` (or `.Impeller.iOS`) |
| Android, Skia- or Impeller-drawn (preview) | macOS, Windows or Linux | `dotnet run --project src/MauiGallery.Skia.Android` (or `.Impeller.Android`) |
| Windows, Skia- or Impeller-drawn (preview) | Windows (builds anywhere) | `dotnet run --project src/MauiGallery.Skia.Windows` (or `.Impeller.Windows`) |
| Linux, Skia- or Impeller-drawn (preview) | Linux (builds anywhere) | `dotnet run --project src/MauiGallery.Skia.Linux` (or `.Impeller.Linux`) |

Before running the native AppKit version, also run `dotnet workload restore src/MauiGallery.MacOS` to install its
`macos` workload. Use `sudo` if .NET is installed system-wide, as in step 2.

The Skia- and Impeller-drawn web versions need the `wasm-tools` workload (their renderers link into
`dotnet.native.wasm`). Publish one and serve the folder with any static file server:

```bash
dotnet publish src/MauiGallery.Skia.Web -c Release -o publish-skia        # or src/MauiGallery.Impeller.Web
cd publish-skia/wwwroot && python3 -m http.server 8080
```

To try the renderer switch locally, put the three builds in one folder as `.github/workflows/web.yml` does: the
`net11.0-browser` publish of `src/MauiGallery` at the root, and the Skia and Impeller builds in `skia/` and `impeller/`.

If more than one simulator, emulator or device is available, `dotnet run` asks which one to use. Add `--list-devices`
to see them, or `--device <id>` to pick one. Running on a physical iPhone or iPad also needs an Apple developer account
and a provisioning profile. In an IDE, open `MauiGallery.slnx`, pick a target and press <kbd>F5</kbd>.

> [!NOTE]
> The Map page needs a key on two platforms. Android uses Google Maps: add `-p:MapsApiKey=<your key>` to the Android
> command, or the page tells you it's missing. Windows uses Azure Maps: paste your own key on the Map page, or build
> with `-p:AzureMapsKey=<your key>`. iOS and macOS use Apple Maps and need no key.

## Feedback and contributing

Found a bug, or missing a control, an example or a platform note? Contributions are very welcome.

- [Open an issue](https://github.com/jfversluis/maui-gallery/issues). For bugs, include your device, OS version, the
  app version (Settings, About) and the steps to reproduce.
- Looking for a place to start? Try an issue labeled
  [help wanted](https://github.com/jfversluis/maui-gallery/issues?q=is%3Aopen+is%3Aissue+label%3A%22help+wanted%22)
  or [good first issue](https://github.com/jfversluis/maui-gallery/issues?q=is%3Aopen+is%3Aissue+label%3A%22good+first+issue%22).
- [CONTRIBUTING.md](CONTRIBUTING.md) walks you through adding a sample page, and
  [docs/design-system.md](docs/design-system.md) explains the look and feel.

This repository is also set up for AI coding agents: [AGENTS.md](AGENTS.md), agent skills in
[.github/skills](.github/skills) and DevFlow let agents such as GitHub Copilot build, run, inspect and verify the app.
See [docs/agents.md](docs/agents.md).

## Learn more

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [Build mobile and desktop apps with .NET MAUI](https://learn.microsoft.com/training/paths/build-apps-with-dotnet-maui/)
  on Microsoft Learn
- [.NET MAUI samples](https://github.com/dotnet/maui-samples)
- [.NET MAUI on GitHub](https://github.com/dotnet/maui)
- [.NET MAUI Labs](https://github.com/dotnet/maui-labs): DevFlow, the `maui` CLI and the agent skills used here

## Contributors

Thanks to everyone who has contributed!

[![Avatars of the project contributors](https://contrib.rocks/image?repo=jfversluis/maui-gallery)](https://github.com/jfversluis/maui-gallery/graphs/contributors)

## License and privacy

The .NET MAUI Gallery is licensed under the [MIT license](LICENSE). Third-party fonts and icons are listed in the app
under Settings, Third-party notices. The app itself collects no data; see the [privacy policy](docs/privacy.md).
