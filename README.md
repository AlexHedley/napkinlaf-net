# Napkin UI for Blazor

[![C#](https://img.shields.io/badge/C%23-.NET%2010-512BD4?logo=dotnet&logoColor=white)](https://github.com/alexhedley/pdfnet)
[![Razor](https://img.shields.io/badge/Razor-Blazor-512BD4?logo=dotnet&logoColor=white)](https://github.com/alexhedley/pdfnet)
[![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?logo=blazor&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![HTML5](https://img.shields.io/badge/HTML5-markup-E34F26?logo=html5&logoColor=white)](https://github.com/alexhedley/pdfnet)
[![JavaScript](https://img.shields.io/badge/JavaScript-ES6-F7DF1E?logo=javascript&logoColor=black)](https://github.com/alexhedley/pdfnet)
[![CSS3](https://img.shields.io/badge/CSS3-styles-1572B6?logo=css3&logoColor=white)](https://github.com/alexhedley/pdfnet)
[![YAML](https://img.shields.io/badge/YAML-workflows-CB171E?logo=yaml&logoColor=white)](https://github.com/alexhedley/pdfnet)
[![Made with GitHub Copilot](https://img.shields.io/badge/Made%20with-GitHub%20Copilot-276749?logo=githubcopilot&logoColor=white)](https://github.com/features/copilot)

[![Build and test](https://github.com/AlexHedley/napkinlaf-net/actions/workflows/ci.yml/badge.svg)](https://github.com/AlexHedley/napkinlaf-net/actions/workflows/ci.yml)
[![Publish and release](https://github.com/AlexHedley/napkinlaf-net/actions/workflows/release.yml/badge.svg)](https://github.com/AlexHedley/napkinlaf-net/actions/workflows/release.yml)
[![Deploy showcase to GitHub Pages](https://github.com/AlexHedley/napkinlaf-net/actions/workflows/pages.yml/badge.svg)](https://github.com/AlexHedley/napkinlaf-net/actions/workflows/pages.yml)

[![NuGet Version](https://img.shields.io/nuget/v/NapkinLaf.Components.svg?logo=nuget)](https://www.nuget.org/packages/NapkinLaf.Components/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/NapkinLaf.Components?logo=nuget/)](https://www.nuget.org/packages/NapkinLaf.Components/)

A playful, hand-drawn component library, theme, and interactive showcase for .NET 10 Blazor, inspired by the original [Napkin Look & Feel](https://napkinlaf.sourceforge.net/) for Java. It's designed to make works in progress look like works in progress.

## Site

- https://alexhedley.com/napkinlaf-net/
- https://alexhedley.com/napkinlaf-net/docs/
- https://alexhedley.com/napkinlaf-net/site/

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (including the .NET 10 runtime), then run:

```sh
dotnet build NapkinLaf.slnx
dotnet run --project src/NapkinLaf.Server
```

Open the address printed in the terminal. `NapkinLaf.Server` is the Interactive
Server host; its interactive controls require a live connection to the server.
The solution includes the component library, shared showcase library, server host (`NapkinLaf.Server`), WebAssembly host, story catalog, DocFX API documentation, and test projects. Run the bUnit suite with `dotnet test NapkinLaf.slnx`; run the separate rendering checks with `dotnet run --project tests/NapkinLaf.Components.Tests`.

Build the API reference site after building the library:

```sh
dotnet tool restore
dotnet build src/NapkinLaf.Components -c Release
dotnet tool run docfx -- docs/docfx.json
```

The generated site is in `docs/_site`. The Pages deployment also publishes it
at `/docs/`.

Run the standalone WebAssembly demo locally with:

```sh
dotnet run --project src/NapkinLaf.Wasm
```

Both demo hosts use the pages and static assets in `src/NapkinLaf.Showcase`.
For GitHub Pages, select **GitHub Actions** as the repository's Pages source.
The Pages workflow publishes the WebAssembly host on pushes to `main` or by
manual dispatch. It configures the site base path and a `404.html` fallback
for direct navigation to sample routes; GitHub Pages serves those fallback
responses with HTTP 404 even when the client-side route exists.

## Marketing site

The standalone vanilla HTML, CSS, and JavaScript site in [`site/`](site/) introduces
the library, shows its controls, and links to the showcase and documentation.
Serve it locally with `python3 -m http.server 8000 --directory site` and open
`http://localhost:8000/`. It needs no build or .NET runtime; copy the entire
directory to deploy it independently. The Pages workflow publishes it at
[`/site/`](https://alexhedley.github.io/napkinlaf-net/site/) alongside the
showcase and documentation. The Blazing Story catalog is an interactive server
app and must be run separately as described below.

The site uses standalone HTML examples styled with the component theme; the
showcase and story catalog demonstrate the actual Blazor components. It
contains copies of the component stylesheet, SVGs, font and font license, and
brand artwork. When the originals change, update the corresponding files in
`site/assets/` as well.

## Sample pages

Choose **Sample pages** in the demo to explore `/samples/swingset`,
`/samples/tables`, `/samples/desktop`, and `/samples/forms`. Three scenes
reinterpret the original Java SwingSet reference pictures; a forms-and-notebook
workshop covers the remaining controls. See the [page guide, screenshots, and
coverage matrix](docs/sample-pages.md).

## Component stories

Run the [Blazing Story](https://github.com/jsakamoto/BlazingStory) catalog separately to read the introduction and explore interactive stories for the themed controls and reusable components:

```sh
dotnet run --project src/NapkinLaf.Stories --environment ASPNETCORE_ENVIRONMENT=Development --urls http://localhost:5188
```

Open the printed address to see the introduction, then choose a story in the sidebar. Development mode makes the referenced component library's static assets available when running from the project; without it, the theme CSS and JavaScript may return 404. The catalog uses interactive server rendering and the same stylesheet as the demo. Blazing Story is a prerelease dependency licensed under MPL-2.0. See the [screenshots](docs/README.md).

The [control roadmap](docs/control-roadmap.md) tracks coverage of the original Swing look and feel.
The [component library plan](docs/component-library-plan.md) documents the extraction into a reusable Razor Class Library.

## Reference gallery

The source reference images are named by subject and collected in [`reference/`](reference/), in numeric order:

| | | |
| --- | --- | --- |
| ![IntelliJ IDE](reference/intellij-ide.jpeg)<br>IntelliJ IDE | ![NetBeans collaboration workspace](reference/netbeans-collaboration.jpeg)<br>NetBeans collaboration | ![NetBeans options dialog](reference/netbeans-options.jpeg)<br>NetBeans options |
| ![Swing table](reference/swing-table.jpeg)<br>Swing table | ![File chooser](reference/file-chooser.jpeg)<br>File chooser | ![Blueprint frames](reference/blueprint-frames.jpeg)<br>Blueprint frames |
| ![Paper tree](reference/paper-tree.jpeg)<br>Paper tree | ![Slider demo](reference/slider-demo.jpeg)<br>Slider demo | ![Combo box demo](reference/combo-box-demo.jpeg)<br>Combo box demo |
| ![Progress demo](reference/progress-demo.jpeg)<br>Progress demo | ![Disabled image buttons](reference/disabled-image-buttons.jpeg)<br>Disabled image buttons | ![Enabled image buttons](reference/enabled-image-buttons.jpeg)<br>Enabled image buttons |
| ![Chooser toolbar detail](reference/chooser-toolbar-detail.jpeg)<br>Chooser toolbar detail | | |

## Brand assets

The Napkin UI logo, icons, app manifest, and 1200 × 630 social preview live in [`src/NapkinLaf.Showcase/wwwroot/brand/`](src/NapkinLaf.Showcase/wwwroot/brand/). The app uses the SVG icon as its favicon and the PNG preview for Open Graph and Twitter cards. The SVG preview is the editable source for the PNG. See the [asset notes](src/NapkinLaf.Showcase/wwwroot/brand/README.md) for reuse guidance.

## Use the component library

Reference [`src/NapkinLaf.Components`](src/NapkinLaf.Components/README.md) from your Blazor app:

```sh
dotnet add path/to/YourApp.csproj reference src/NapkinLaf.Components/NapkinLaf.Components.csproj
```

Add `@using NapkinLaf.Components` to `_Imports.razor` and load the stylesheet in your HTML head:

```html
<link rel="stylesheet" href="_content/NapkinLaf.Components/napkin.css" />
```

```razor
<NapkinTheme>
    <NapkinPanel aria-label="Ideas">
        <NapkinButton Primary="true" OnClick="() => count++">A good idea!</NapkinButton>
        <p>Ideas: @count</p>
    </NapkinPanel>
</NapkinTheme>

@code {
    private int count;
}
```

Use an interactive render mode on the consuming page/app. No service registration or manual script tag is needed. The library provides a theme, buttons, panels, tabs, menus and menu items, tooltips, modal dialogs, and split panes with content slots and bindings; the demo and story catalog both reference it directly. See the [API and setup guide](src/NapkinLaf.Components/README.md) for all parameters and examples.

The library owns the stylesheet, SVGs, JavaScript, and font. Native controls remain supported: use `napkin-input` for text inputs and `napkin-button` for native buttons inside `NapkinTheme` (or a `napkin-theme` container). Checkboxes and range inputs are styled inside the themed container. Override CSS custom properties on `.napkin-theme` to adjust the palette. `src/NapkinLaf.Showcase/wwwroot/app.css` contains only the showcase layout.

Additional classes include `napkin-label`, `napkin-panel`, `napkin-progress`, `napkin-toolbar`, `napkin-toolbar-separator`, `napkin-separator`, `napkin-list`, `napkin-table`, and `napkin-scroll`. The extended stories demonstrate `napkin-menu-bar`, `napkin-menu`, `napkin-menu-items`, `napkin-menu-separator`, `napkin-tooltip`, `napkin-tree`, `napkin-dialog`, `napkin-root`, `napkin-desktop`, `napkin-window`, `napkin-desktop-icon`, `napkin-split`, `napkin-tabs`, `napkin-tab-list`, `napkin-tab`, `napkin-tab-panel`, `napkin-editor`, and `napkin-rich-editor`. Use native elements and accessible labels as shown in the stories. For an invalid field, set `aria-invalid="true"` and associate an explanation; the `napkin-error` class styles the message. An editable combo box can use an input with a native `datalist`. Apply `napkin-range-vertical` to a vertical range input, and use `napkin-range-ticks` for visual tick labels.

Wrap a tooltip trigger and its `napkin-tooltip-text` in `NapkinTooltip` to support Escape dismissal; associate the trigger with the tooltip using `aria-describedby`.

Build a local NuGet package with `dotnet pack src/NapkinLaf.Components -c Release -o artifacts/packages`; this does not publish to a feed. See [validation instructions](tests/README.md) for rendering and browser checks.

## CI and releases

GitHub Actions builds the solution, runs the bUnit, rendering, and headless
browser-controller checks, and uploads a local package on pull requests and
pushes to `main`. Those builds use the non-release package version `0.0.0-ci`
and do not publish it. They create NuGet symbol packages alongside the package
and release both assets.

To publish `NapkinLaf.Components`, configure [NuGet.org trusted
publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)
under the user or organization that owns the package. Set the policy's
repository owner to `AlexHedley`, repository to `napkinlaf-net`, workflow
file to `release.yml`, and environment to `nuget`. Scope it to
`NapkinLaf.Components` and allow publishing new versions (and new packages for
the first publication, if applicable). Set the Actions variable `NUGET_USER`
at the repository or `nuget` environment level to the NuGet.org account
username associated with the policy, not an email address. The workflow
exchanges GitHub's OIDC token for a short-lived NuGet API key; no long-lived
NuGet API-key secret is required.

The repository must allow the workflow's `GITHUB_TOKEN` to write packages and
releases; an existing GitHub package must also grant this repository access. The workflow
uses the `nuget`, `github-packages`, and `release` environments, which can be
protected with required reviewers. GitHub Packages defaults to private
visibility on first publication.

After merging the workflows into the default branch, push a new tag such as
`v1.2.3` or `v1.2.3-rc.1` from a commit on that branch. The release workflow
validates the tag and commit, builds and tests that commit, and publishes
the same versioned package to NuGet.org and GitHub Packages before creating a
GitHub release with the package attached. Prerelease tags create prereleases.
Protect release tags and environments to restrict who can publish.

After the first stable package release, set the repository Actions variable
`PACKAGE_VALIDATION_BASELINE_VERSION` to that published version. Subsequent
release builds then run the SDK's package API compatibility checks against it.

Publishing to the two registries is not atomic. If one job fails, inspect the
registry results and re-run only failed jobs after correcting the issue; do not
re-run successful publication jobs for the same immutable version. If a
registry already contains that version, verify its contents and resolve the
conflict manually rather than skipping duplicates. No credentials or release
tags are created by these workflows. If release creation partially succeeds,
inspect and complete the existing GitHub release manually before retrying.

The library is an independent interpretation, not a port of the Java project's assets or code. The bundled Patrick Hand font is by Patrick Wagesreiter and is distributed under the SIL Open Font License; its [license](src/NapkinLaf.Components/wwwroot/fonts/OFL.txt) ships in the library.
