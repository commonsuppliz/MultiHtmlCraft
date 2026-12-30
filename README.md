# MultiHtmlCraft
A lightweight, cross-platform HTML, CSS in C# (.NET 10 or later).  

It shares a single core engine capable of running in **Headless Mode** (HTML parsing, DOM construction, and JavaScript (ClearScript V8 Script Engine, NiL.Js) execution without a display surface) as well as **GUI Rendered Mode** hosted inside **WinForms** control for Windows OS and **Avalonia UI** control for Windows, Linux , MacOS with javascipt  and etc.

 
<p align="center">
   <img src="MultiHtmlCraftologo6.png" alt="MultiHtmlCraftProject Logo" width="300" height="300" />
</p>



## Project Overview

<p align="center">
<img src="ProjectMultiHtmlCraft3.png" alt="Screen Image of Avalonia or Winforms">
</p>

MultiHtmlCraft is a .NET library for HTML parsing, DOM construction, and rendering. It aims to provide a lightweight alternative to full browser engines for server-side or headless client-side processing scenarios.

The library is written in C#. It has no dependency on other html parsers and other rendering engines such as trident gecko, webKit, chromium. It supports both Windows and cross-platform builds using conditional compilation and platform-specific dependencies.

The original "fair[dll='fair'] V1" project was designed for .NET Framework 1.1 and Mono (Windows and Linux) with JavaScript integration using IKVM and Java Rhino Library. This version is no longer supported or maintained.

The modern   "fair[dll='fair'] V2" project targets .NET 10.0 and later. It offers improved performance, modern .NET APIs, and better script engine integration (async/await, `HttpClient`, and other current APIs).

## Supported Web APIs

The following table lists representative Web APIs provided by `MultiHtmlCraft.Core`. Implementation status may change over time; please open an issue or pull request if you need additional APIs or more detailed behavior.

| API | Status | Notes |
|---|---:|---|
| `Document.createElement()` | Implemented | Element creation supported |
| `Document.createTextNode()` | Implemented | Text node creation supported |
| `Document.createEvent()` | Implemented | Basic event creation |
| `Document.querySelector()` | Implemented | CSS selector lookup |
| `Document.querySelectorAll()` | Implemented | Multiple selector lookup |
| `Document.getElementById()` | Implemented | Get element by id |
| `Document.getElementsByClassName()` | Implemented | Get elements by class name |
| `Document.getElementsByTagName()` | Implemented | Get elements by tag name |
| `Element.appendChild()` | Implemented | Append child node |
| `Element.insertBefore()` | Implemented | Insert before reference node |
| `Element.replaceChild()` | Implemented | Replace child node |
| `Element.removeChild()` | Implemented | Remove child node |
| `Element.contains()` | Implemented | Containment check |
| `Element.getBoundingClientRect()` | Implemented | Returns layout rectangle |
| `getComputedStyle()`| Implemented | getComputeAStyle style  |
| `Element.setAttribute()` / `Element.getAttribute()` | Implemented | Attribute manipulation |
| `DOMParser.parseFromString()` | Implemented | Parse string to DOM |
| `CSStyleSheet.addRule()` | Implemented | Add basic CSS rule |
| `HTMLCanvasElement.getContext("2d")` | Implemented | Canvas 2D API available |
| `MediaElement` | audio support Implemented | video no-op at present |
| `WebGLContext` | Present (limited) | Mostly no-op at present |
| `AudioContext` | Present (limited) | Mostly no-op at present |
| `XMLHttpRequest` | Implemented  | Basic GET/POST, headers, events (`readyState`, `onload`, `onerror`, `responseXML` etc.) |
| `fetch` | Implemented |  headers, response handling |
| `WebSocket` | Implemented | provides basic WebSocket handling |
| `MutationObserver` | Implemented | provides basic MutationObserver functictionarity|
| Window basic events (`load`, `resize`, `click`, etc.) | Implemented (basic) | Event listener registration and dispatch supported |
| `Element.addEventListener()` / `Element.removeEventListener()` | Implemented | DOM event handling supported |


## Solution structure

- `MultiHtmlCraft.Core` — Core library (targets: `net10.0;net10.0-windows`)
- `ClearScriptProcessor` — Script processing integration (referenced)
- `NilJsProcessor` — JavaScript processing/emulation (referenced)
- `MultiHtmlCraft.Interfaces` — Shared interfaces (referenced)

See the solution explorer for the full project list and references.

## Layout Engine & Architecture

- Modular architecture with clear separation of concerns: parsing, DOM, rendering, and scripting.
- Parse HTML, XML, and SVG into a DOM tree (HtmlDocument, XmlDocument, SvgDocument)
- HTMLDocuement can be rendered using a layout engine that supports CSS and basic HTML elements with script integration.
- The core library (`MultiHtmlCraft.Core`) handles HTML parsing, DOM modeling, and rendering abstractions.
- Script engine integrations are provided by separate projects that implement the `IScriptProcessor` interface.
- The rendering front-end requires further layout engine needs many improvements.

## Key settings & dependencies

- Target frameworks: `net10.0;net10.0-windows`.
- The current default script processor for `MultiHtmlCraft.Core` is JavaScript.
- Windows-specific build defines `WINDOWS;WINFORMS` and sets `UseWindowsForms` when targeting `net10.0-windows`.
- Linux-specific and MacOS-specific build defines `!WINDOWS` and sets the appropriate flags when targeting `net10.0`.
- Notable NuGet packages (from `MultiHtmlCraft.Core.csproj`):
  - `SkiaSharp`
  - `Avalonia.Skia`
  - `Svg`
  - `System.Drawing.Common`
  - `NLog`

## Script Engine Integration

- Script engine integrations should implement the `IScriptProcessor` and `IScriptScope` interfaces.
- For security reasons, HTTP/HTTPS scripts must be downloaded and executed only from pre-registered, authorized, trusted hosts.
- Currently supported script engines:
  - ClearScript V8 (via the `ClearScriptProcessor` project)
  - NilJS (via the `NilJsProcessor` project)
- Variables and functions may be exposed to the script engine's scope via `IScriptScope` methods to enable interaction between scripts and the DOM.

## Javascript Frameork

- JQuery ver 3.7.1, ver 4.0.0 can be compiled for basic api.
- Vue.js ver 3.x can be compiled for basic api.

## GUI Platforms

- WinForms is supported on Windows (GDI). Avalonia support for cross-platform GUI for MacOS, Linuex rendering is almost compmpleted.
- Due to Windows GDI limitations, some Canvas 2D APIs are not available on the WinForms platform.
- Skia-based rendering is under development for headless and cross-platform scenarios.

Other GUI platforms may be supported in future releases.

## Build (local)

Command line:
- Restore and build:
  - `dotnet restore`
  - `dotnet build -c Release`
- Build the solution explicitly:
  - `dotnet build MultiHtmlCraft.Core.sln -c Release`

Visual Studio:
- Open the solution, then use the menu Build > Build Solution.

Notes:
- When building for Windows-specific features, choose the `net9.0-windows` TFM.

## Tests

Run unit tests (if present):
- `dotnet test`
- For no-build test runs: `dotnet test --no-build`

## Running / Rendering

- WinForms, Avalonia (in development), and Skia-based rendering are supported or under development.

### UI Form Test (with WinForms Form, AvaloniaUI Form)


Winforms Form

```
cd .\MultiHtmlCraft_Winforms_Test
dotnet build MultiHtmlCraft_WinFormsControl_Test.sln -c Debug
```

AvaloniaUI Form
```
cd .\MultiHtmlCraft_AvaloniaControl_Form_Test
dotnet build MultiHtmlCraft.AvaloniaControl_Form_Test.sln -c Debug
```


## Font management

- Built-in font cache and APIs to enumerate and register custom fonts on non-Windows platforms.
- If your application exposes font upload endpoints or APIs, document accepted formats and any size limits.

## Packaging & publishing

- Create NuGet packages with `dotnet pack`.
- Publish with `dotnet nuget push` or GitHub Packages.
- Versioning follows `Version`, `AssemblyVersion`, and `FileVersion` in project files (example: `0.90.10`).

## Contributing

- Open issues for bugs and feature requests.
- Send focused pull requests with tests and clear descriptions.
- Follow project code conventions and `Nullable` settings (`<Nullable>enable</Nullable>`).

## License

- MIT License. See the `LICENSE` (MIT License) file for details.

## Common commands

- Add and commit README:
  - `git add README.md && git commit -m "Add solution README" && git push`
- Clean and rebuild:
  - `dotnet clean && dotnet build -c Release`

## Contact / Repository

- Repository: https://github.com/commonsuppliz/MultiHtmlCraft
