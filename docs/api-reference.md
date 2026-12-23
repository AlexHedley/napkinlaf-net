# NapkinLaf.Components

NapkinLaf.Components is a .NET 10 Razor Class Library with reusable Blazor
controls and a scoped, hand-drawn paper-and-ink theme. Add the package to a
Blazor app:

```sh
dotnet add package NapkinLaf.Components
```

Import the component namespace and stylesheet:

```razor
@using NapkinLaf.Components
```

```html
<link rel="stylesheet" href="_content/NapkinLaf.Components/napkin.css" />
```

Set an interactive render mode on the consuming page or application for event
handling and JavaScript-enhanced components. The library supports server and
WebAssembly hosts.

## Components

- [NapkinTheme](xref:NapkinLaf.Components.NapkinTheme) scopes the theme to a
  content subtree.
- [NapkinButton](xref:NapkinLaf.Components.NapkinButton) provides a themed
  button with native button semantics.
- [NapkinPanel](xref:NapkinLaf.Components.NapkinPanel) groups content in a
  themed section.
- [NapkinTabs](xref:NapkinLaf.Components.NapkinTabs) provides keyboard-
  accessible tabs with templated selected content.
- [NapkinMenu](xref:NapkinLaf.Components.NapkinMenu) and
  [NapkinMenuItem](xref:NapkinLaf.Components.NapkinMenuItem) compose
  keyboard-accessible disclosure menus.
- [NapkinTooltip](xref:NapkinLaf.Components.NapkinTooltip) adds Escape
  dismissal behavior to tooltip content.
- [NapkinDialog](xref:NapkinLaf.Components.NapkinDialog) presents accessible
  modal content.
- [NapkinSplitPane](xref:NapkinLaf.Components.NapkinSplitPane) divides content
  with an adjustable, keyboard-accessible divider.
- [NapkinTabItem](xref:NapkinLaf.Components.NapkinTabItem) describes an item
  displayed by `NapkinTabs`.

The [complete component setup and usage guide](https://github.com/AlexHedley/napkinlaf-net/blob/main/src/NapkinLaf.Components/README.md)
includes examples and parameter behavior. The [generated API reference](xref:NapkinLaf.Components)
documents the public types and their XML summaries.
