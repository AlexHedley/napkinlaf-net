# NapkinLaf.Components

A .NET 10 Razor Class Library with reusable Blazor controls and a scoped,
hand-drawn paper-and-ink theme. Neither the demo nor Blazing Story is a runtime
dependency. The package references `Microsoft.AspNetCore.Components.Web` so it
can be used from both server-rendered and WebAssembly Blazor apps.

## Setup

Reference this project (or a locally packed `NapkinLaf.Components` package)
from a Blazor app and add this import to `_Imports.razor`:

```razor
@using NapkinLaf.Components
```

Load the stylesheet in your app's HTML head:

```html
<link rel="stylesheet" href="_content/NapkinLaf.Components/napkin.css" />
```

No service registration or manual script tag is needed. `NapkinTabs`,
`NapkinMenu`, `NapkinDialog`, and `NapkinTooltip` import
`_content/NapkinLaf.Components/napkin.js` after their first render to attach
their browser-side behavior; CSS-only components do not import it. Set an
interactive render mode on the consuming page/app; the library does not assign a render mode.
The demo validates Interactive Server and standalone WebAssembly hosting.
Static SSR renders markup but cannot handle events, bindings, or modal opening.
Do not set a separate render-mode boundary on a component receiving a
`RenderFragment`; place the boundary on the consuming page instead.

```razor
<NapkinTheme>
    <NapkinPanel aria-label="Ideas">
        <NapkinButton Primary="true" OnClick="() => idea = string.Empty">A good idea!</NapkinButton>
        <label for="idea">Your idea</label>
        <input id="idea" class="napkin-input" @bind="idea" />
    </NapkinPanel>
</NapkinTheme>

@code {
    private string idea = "";
}
```

Use the existing `napkin-*` classes on native controls when no behavior wrapper
is needed. SVGs and the SIL-OFL Patrick Hand font ship beside the stylesheet.
The bundled font's license is `wwwroot/fonts/OFL.txt`.

## Public components

| Component | Main parameters |
| --- | --- |
| `NapkinTheme` | `ChildContent`, `Class`, additional HTML attributes |
| `NapkinButton` | `ChildContent`, `Primary`, `Disabled`, `Type`, `OnClick`, `Class`, additional HTML attributes; defaults to `type="button"` |
| `NapkinPanel` | `ChildContent`, `Class`, additional HTML attributes; renders a `section` |
| `NapkinTabs` | `Items` (`IReadOnlyList<NapkinTabItem>`), `Label`, `@bind-ActiveKey`, templated `ChildContent` receiving the selected key |
| `NapkinMenu` | `Label`, `ChildContent`, `SummaryClass` (e.g. `napkin-button`); native disclosure with nested menus, outside-click/Escape dismissal |
| `NapkinMenuItem` | `ChildContent`, `Disabled`, `OnClick`; selecting an enabled item closes its menus and returns focus |
| `NapkinTooltip` | `ChildContent`; Escape dismissal while preserving focus, reopens on renewed hover or focus |
| `NapkinDialog` | `Title`, `@bind-Open`, `ChildContent`; native modal with Escape cancellation and focus return |
| `NapkinSplitPane` | `First`, `Second`, pane labels, `DividerLabel`, `@bind-Position`, `Minimum`, `Maximum`, `Disabled` |

`NapkinTabItem` has `Key`, `Label`, and optional `Disabled` properties. Keys
must be nonempty and unique. An unavailable selected key falls back to the
first enabled tab; all-disabled/empty sets render no panel. Arrow keys wrap
and skip disabled tabs; Home/End select the first/last enabled tab.

```razor
<NapkinTabs Items="tabs" Label="Idea details" @bind-ActiveKey="active">
    <ChildContent Context="key">
        <p>Selected: @key</p>
    </ChildContent>
</NapkinTabs>

<NapkinMenu Label="File">
    <NapkinMenuItem OnClick='() => active = "notes"'>New sketch</NapkinMenuItem>
    <NapkinMenuItem Disabled="true">Save</NapkinMenuItem>
</NapkinMenu>

<NapkinButton OnClick="() => open = true">Discard sketch</NapkinButton>
<NapkinDialog Title="Discard this sketch?" @bind-Open="open">
    <p>This cannot be undone.</p>
    <NapkinButton OnClick="() => open = false" autofocus>Keep it</NapkinButton>
</NapkinDialog>

@code {
    private readonly NapkinTabItem[] tabs =
    [
        new("notes", "Notes"),
        new("materials", "Materials"),
        new("later", "Later", Disabled: true)
    ];
    private string active = "notes";
    private bool open;
}
```

The split position is a percentage clamped to the supplied bounds (default
20–80). Bounds must satisfy `1 <= Minimum < Maximum <= 99`. On narrow screens
the panes stack and the divider is hidden; the configured ratio is preserved.

The NuGet package includes XML API documentation and a Source Link-enabled
symbol package for debugging. Package API validation is enabled; after the
first stable package release, set the `PACKAGE_VALIDATION_BASELINE_VERSION`
Actions variable to the published version to check future releases for
compatibility with that baseline.

## Build and package

```sh
dotnet build src/NapkinLaf.Components
dotnet pack src/NapkinLaf.Components -c Release -o artifacts/packages
dotnet test tests/NapkinLaf.Bunit.Tests
dotnet run --project tests/NapkinLaf.Components.Tests
```

Packing locally does not publish. See the repository's [CI and release
instructions](https://github.com/AlexHedley/napkinlaf-net#ci-and-releases)
for the tag-triggered publishing workflow and `tests/README.md` for the
browser controller checks.
