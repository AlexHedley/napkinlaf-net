# Tests and component checks

Run the bUnit/xUnit suite for all reusable components and shared showcase
pages with the .NET 10 SDK/runtime:

```sh
dotnet test NapkinLaf.slnx
```

The bUnit project mocks JavaScript interop and tests rendering, events,
bindings, validation, and controller calls. It does not execute browser
JavaScript or verify browser layout; use the browser checks below for those.

The existing dependency-free rendering checks remain a separate console
project; `dotnet test` does not run them:

```sh
dotnet run --project tests/NapkinLaf.Components.Tests
```

It uses ASP.NET Core's `HtmlRenderer` to check button semantics and attribute
forwarding, tab selection and unique IDs, invalid parameters, split bounds,
and static dialog markup. JavaScript calls during static rendering fail the run.

For browser-controller checks, serve the repository root locally:

```sh
python -m http.server 5192 --bind 127.0.0.1
```

Open `http://127.0.0.1:5192/tests/browser/components.html` in a browser. Every
line must start with `PASS`; the result element must have `data-passed="true"`.
This fixture imports the real library module and checks disabled-tab skipping,
keyboard wrapping/Home/End, multiple instances, cleanup, nested menu dismissal,
outside clicks, modal focus, and modal disposal.
It also checks tooltip Escape dismissal, the sample notebook's scoped
formatting, plain-text paste, unsupported-tag rejection, and paste-listener
cleanup.

The [sample page guide](../docs/sample-pages.md#interaction-checks) lists the
integrated page scenarios, including responsive layouts and numeric sorting.

Also run the story catalog and exercise its integrated Blazor examples:

```sh
dotnet run --project src/NapkinLaf.Stories --environment ASPNETCORE_ENVIRONMENT=Development --urls http://localhost:5188
```

Development mode serves the referenced library's CSS and JavaScript when
running from the project. The .NET 10 runtime must be installed.

- Tabbed pane / Independent instances: change each tab set with arrow keys;
  the other panel must not change.
- Menus / Remove one instance: remove the temporary menu; the persistent menu
  must still dismiss on action, Escape, and outside click.
- Option pane / Confirmation: open the modal, cancel with Escape, reopen it,
  and choose Discard. Cancellation and action must restore trigger focus.
- Split pane / Resizable panes: change the divider with arrow keys; the ratio
  and bound percentage must agree, staying between 20 and 80.

Build both apps and pack the library without publishing:

```sh
dotnet build src/NapkinLaf.Server
dotnet build src/NapkinLaf.Stories
dotnet pack src/NapkinLaf.Components -c Release -o artifacts/packages
```
