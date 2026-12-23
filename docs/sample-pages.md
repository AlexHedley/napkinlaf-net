# Sample pages

Run the server host with `dotnet run --project src/NapkinLaf.Server`, then use
**Sample pages** in its navigation. These are working pages in the shared
showcase, not screenshots embedded as mock interfaces. The shared sample
navigation lets you move between scenes or return to the original demo. For the
standalone WebAssembly host, run `dotnet run --project src/NapkinLaf.Wasm`.

## Reference-inspired scenes

### SwingSet buttons

Route: `/samples/swingset` (also `/samples`).

The nested tabs, toolbar, window chrome, text/picture button groups, and
right-hand display options follow the original Java button demo's composition.
Try the radio-button and checkbox tabs, disable the preview controls, change
their borders/fill/padding/alignment, and open the Help menu's modal.
Keyboard focus indicators are intentionally never hidden.

![SwingSet-inspired button groups and display options](screenshots/samples/swingset.png)

### SwingSet table

Route: `/samples/tables`.

The original table screenshot inspired the settings strip, compact grid,
color swatches, and row selection. Sort any column (numbers sort numerically),
choose single/multiple selection, filter to an empty state, change the grid
lines/row spacing, reorder columns with the labelled move buttons, resize the
selected column, and preview a report with configurable header and footer.
The sketch column uses original inline SVG artwork.

![SwingSet-inspired favorite-things table](screenshots/samples/tables.png)

### Blueprint desktop

Route: `/samples/desktop`.

The original blue desktop with yellow internal frames becomes a responsive
drafting workspace. Create up to six frames, minimize/restore, maximize,
close, restore all, or confirm clearing the workspace. Enable overlapping
arrangement to reposition and resize frames with keyboard-operable range
controls, bring a selected frame forward, and configure each new frame's
capabilities. Its sailboat drawing is new inline SVG artwork, not one of the
Java project's image assets. Pointer dragging is intentionally not required.

![Blueprint workspace with yellow paper frames and a frame generator](screenshots/samples/desktop.png)

## Forms and notebook

Route: `/samples/forms`.

A practical companion uses a resizable split pane, expandable tree, selectable
list, scrolling field notes, a validated project brief, native file/color
choosers, horizontal/vertical ranges, determinate/indeterminate progress, and
independent notebook tabs. Select text in the rich editor to format it; pasted
content is inserted as plain text.

The reference-file chooser adds a local SVG preview and selected file metadata
only. It does not read or upload file contents.

![Project form, notebook navigation, and editable notes](screenshots/samples/forms.png)

The independent settings and editor tabs can also show the choosers, ranges,
progress indicators, and rich notebook together:

![Paper and progress controls with the rich-text notebook](screenshots/samples/notebook.png)

### Paper studio

Route: `/samples/studio`.

The IDE-inspired studio combines nested, labelled split panes, an expandable
project tree, selectable files, editor source/preview tabs, a formatting
toolbar, a bottom output panel, and a preferences dialog with appearance and
editor categories. Try keyboard navigation through disclosures and tabs, use
the labelled range controls to resize panes, and change the editor preferences.
The source is a read-only local preview; the studio does not persist files.

![Nested paper studio panes and editor tools](screenshots/samples/studio.png)

![The studio panes stacked for a mobile viewport](screenshots/samples/studio-mobile.png)

### IntelliJ-inspired IDE

Route: `/samples/intellij`.

Based on [the IntelliJ reference](../reference/intellij-ide.jpeg), this Java
workspace has project and structure panes, a build-target pane, file tabs,
editable in-memory buffers, a resizable project pane, project/structure pane
switching, side tool shortcuts, a workspace status bar, and bottom tool windows.
Switch files to keep edits during the page session; use File / Reset sample
files to restore them. Build and Run show clearly labeled simulated output:
they do not compile or execute code, and edits are not saved. The structure
outline and TODO item are sample data, not results parsed from the editor.

![Java IDE with a project tree, editor, and tool window](screenshots/samples/intellij.png)

### NetBeans-inspired workspace

Route: `/samples/netbeans`.

The [collaboration](../reference/netbeans-collaboration.jpeg) and
[options](../reference/netbeans-options.jpeg) references inspired a project navigator,
collaboration session sidebar, shared-files and conversation panels, bottom
output area, Java editor, participant presence, and a multi-category options
dialog. Presence, memory, and conversation details are illustrative only; no
collaboration service is connected. Notes and edits remain in the page; no
messages or files are sent. The build and FindBugs options are simulated.
Editor options apply wrapping and text size, while Cancel discards pending
changes.

![NetBeans-inspired collaboration workspace](screenshots/samples/netbeans.png)

![NetBeans-inspired editor and options dialog](screenshots/samples/netbeans-options.png)

Both hosts run the same interactive sample pages: the server host uses
Interactive Server, while the standalone host runs the UI in WebAssembly. State
belongs to the current page instance; navigating away or reloading resets it.
Notebook edits also reset when switching editor tabs. There is no save/upload
backend: file selection reads only name/size metadata, and the sample
passphrase is not stored. Indeterminate progress is an explicitly labeled
animation preview.

## Component coverage

All nine public Razor components are used in these pages:

| Component | Examples |
| --- | --- |
| `NapkinTheme` | Shared sample layout; nested blueprint palette |
| `NapkinButton` | Text/picture/primary/disabled/toggle buttons, form submit, window actions |
| `NapkinPanel` | Design notes; paper and progress settings |
| `NapkinTabs` | Nested SwingSet tabs; independent project and notebook tabs; disabled Publish tab |
| `NapkinMenu` | SwingSet menu bar; table popup; desktop actions |
| `NapkinMenuItem` | Actions, disabled action, separators, confirmation trigger |
| `NapkinTooltip` | Help tooltip on the validated project brief |
| `NapkinDialog` | Help, report preview, project review, destructive-action confirmation |
| `NapkinSplitPane` | Resizable notebook navigation/workshop columns and nested studio panes, stacked on narrow screens |

The original [43-delegate inventory](control-roadmap.md) is also covered by
native themed web equivalents across the sample pages:

| Original controls | Where to try them |
| --- | --- |
| Button, Checkbox, Radio button, Toggle button | SwingSet family tabs and display options |
| Combo box | SwingSet alignment; table selection mode; form category and editable material/datalist |
| Text field, Formatted text field, Password field, Text area, Spinner | Forms / Project brief |
| Editor pane, Text pane | Forms / Plain text and Rich text notebook tabs |
| Slider, Progress bar | Forms / Paper & progress, including vertical, disabled, and indeterminate examples |
| Scroll bar, Scroll pane, Viewport | Table grid; scrolling field notes; window content |
| Menu bar, Menu, Menu item | SwingSet File/Options/Help |
| Checkbox menu item, Radio menu item | SwingSet Options menu |
| Popup menu, Popup menu separator | Table More menu; desktop workspace actions |
| Separator, Toolbar, Toolbar separator | SwingSet toolbar; notebook formatting toolbar and vertical separator |
| Tooltip | Forms / Project brief Help button, on hover or keyboard focus |
| List, Tree | Forms / Notebook navigation and idea/archive lists |
| Table, Table header | SwingSet table, sortable headings and selectable rows |
| Color chooser, File chooser | Forms / Paper & progress |
| Option pane | Review/confirmation modals; inline form validation alert |
| Label, Panel | Labeled settings groups throughout; reusable notes/settings panels |
| Root pane, Desktop pane, Desktop icon, Internal frame | Blueprint desktop shell, workspace, minimized restore controls, paper windows |
| Split pane, Tabbed pane | Forms split layout; nested/independent tabs; adjustable studio panes |

## Reference provenance

The SourceForge host was unavailable during implementation, so the reference
pictures were inspected in the original project's public source mirror at
commit `9fd446d5dcc87062505a476d29bac7aaae3aa3b7`:

- [NapkinButtons.jpg](https://github.com/std46/napkinlaf/blob/9fd446d5dcc87062505a476d29bac7aaae3aa3b7/site/src/site/NapkinButtons.jpg)
- [NapkinTables.jpg](https://github.com/std46/napkinlaf/blob/9fd446d5dcc87062505a476d29bac7aaae3aa3b7/site/src/site/NapkinTables.jpg)
- [BlueprintFrames.jpg](https://github.com/std46/napkinlaf/blob/9fd446d5dcc87062505a476d29bac7aaae3aa3b7/site/src/site/BlueprintFrames.jpg)

These pages interpret their layouts using this project's own theme, artwork,
and sample data. They do not redistribute the reference screenshots or claim
pixel-perfect Swing parity. Browser-native pickers and focus behavior vary by
platform.

## Interaction checks

- SwingSet: use arrow/Home/End keys in nested tabs; change enabled/border/fill
  and alignment; choose radio/check/toggle states; reset through File.
- Table: sort Number in both directions; switch multiple selection to single;
  filter to no matches and clear it; change grid lines and row spacing; preview
  the visible selection; move and resize columns; edit report header/footer.
- Desktop: minimize/restore/maximize/close; create up to the six-frame cap;
  confirm clearing and create again from the empty state; use overlap mode's
  keyboard sliders to reposition and resize a frame.
- Studio: navigate project disclosures and tabs; resize both split dividers;
  select a note; open preferences and adjust both categories.
- Java IDE: select files from the tree and tabs; edit and switch between
  buffers; inspect the sample structure and TODO; toggle the tool window;
  run the build/run simulations and reset.
- NetBeans: add a local note, switch to the editor, apply or cancel options,
  run the simulated build, and reset the page.
- Forms: submit an invalid reference and out-of-range copy count; correct
  them and review; choose a file; change progress/confidence; toggle animation;
  format selected text; paste HTML and verify only its plain text appears.
- At 390 px and desktop widths: no page-wide horizontal overflow; the table
  scrolls inside its region; split panes stack on narrow screens; window
  controls, form labels, and sample navigation stay usable.
