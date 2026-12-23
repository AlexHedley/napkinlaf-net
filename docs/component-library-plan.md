# Reusable component library

## Goal and scope

Extract a .NET 10 Razor Class Library, `NapkinLaf.Components`, that can be used
without referencing either executable app. Keep the demo and Blazing Story as
consumers, not as the owners of reusable behavior.

The initial public API covered `NapkinTheme`, `NapkinButton`, `NapkinPanel`,
`NapkinTabs`, `NapkinMenu`, `NapkinMenuItem`, `NapkinDialog`, and
`NapkinSplitPane`. Native inputs, tables, trees, and workspace layouts remain
supported through the shared stylesheet. `NapkinTooltip` was added afterward
to encapsulate its keyboard dismissal behavior. Do not wrap every HTML element
merely to rename it; additional components should encapsulate meaningful
behavior.

## Implementation checklist

- [x] Create a packable Razor Class Library using the shared build settings;
  reference the Blazor components package for server and WebAssembly hosts.
- [x] Move the reusable stylesheet, paper/border SVGs, and licensed font into
  the library. Keep showcase layout and branding in the shared showcase.
- [x] Implement composable components with content slots, native semantics,
  parameter validation, event callbacks, and two-way binding where appropriate.
- [x] Give each behavioral component its own DOM-scoped controller. Support
  keyboard tabs, nested disclosure menus, modal dialog cancellation and focus
  return, and a keyboard-adjustable split layout without global singleton state.
- [x] Update both apps to reference the library directly, migrate the related
  stories, and demonstrate multiple independent instances.
- [x] Document consumer setup, public APIs, render-mode requirements, and the
  boundary between CSS-only controls and behavior components.
- [x] Add focused rendering/parameter tests, build both apps, pack the library,
  and exercise interactive behavior and static assets in a browser.

## Compatibility and packaging

The stylesheet URL becomes
`_content/NapkinLaf.Components/napkin.css`. Its relative SVG/font URLs remain
unchanged. Existing `napkin-*` CSS classes retain their names and scoped theme
behavior. Consumers choose their own Blazor render mode; events, binding, and
JavaScript-enhanced components require interactivity.
The package supports both server and WebAssembly hosts. The shared showcase is
used by the Interactive Server and standalone WebAssembly demos.

The library ships component JavaScript as a static web asset and imports it
on demand. Applications do not copy the story catalog's scripts or register
global services. Packaging produces a local NuGet package only; publishing
to a public feed requires the separate [release workflow](../README.md#ci-and-releases).

## Acceptance criteria

The library packs independently; the catalog no longer references the demo;
both apps resolve library assets; existing demo interactions still work.
Tabs, menus, dialogs, and split panes demonstrate their reusable APIs in stories.
Opening or disposing one component must not break another instance. Native
controls remain available for use directly inside `NapkinTheme`.

The [consumer guide](../src/NapkinLaf.Components/README.md) documents the
implemented API. The [validation guide](../tests/README.md) covers the
dependency-free rendering tests and browser checks. Updated tabs, split-pane,
and modal captures appear in the [control gallery](controls.md).
