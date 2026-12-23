# Control roadmap

This inventory follows the 43 UI delegates registered by the original Java
project's [`NapkinLookAndFeel.UI_TYPES`](https://github.com/std46/napkinlaf/blob/9fd446d5dcc87062505a476d29bac7aaae3aa3b7/napkinlaf/src/main/java/net/sourceforge/napkinlaf/NapkinLookAndFeel.java#L48-L61).
Names in parentheses are the original Swing UI types. Web equivalents are
proposed targets, not a promise of one-to-one Swing behavior.

A checked item has a reusable themed web control and a Blazing Story example.
It means **baseline coverage**, not complete feature or visual parity. Unchecked
items may have a one-off demo appearance but do not yet have both a reusable
theme treatment and a story. Keep native semantics, keyboard access, focus,
disabled states, and forced-colors support when implementing the remaining work.

## Buttons and selection

- [x] Button (`ButtonUI`): themed button, primary and disabled states, and stories.
- [x] Checkbox (`CheckBoxUI`): themed native checkbox and checklist story.
- [x] Radio button (`RadioButtonUI`): themed native radio group with checked and disabled states.
- [x] Toggle button (`ToggleButtonUI`): themed button with `aria-pressed` and an interactive story.

## Text and inputs

- [x] Combo box (`ComboBoxUI`): themed native select and editable input with datalist stories.
- [x] Text field (`TextFieldUI`): themed single-line text input and story.
- [x] Formatted text field (`FormattedTextFieldUI`): formatted input story with validation and error states.
- [x] Password field (`PasswordFieldUI`): themed password input.
- [x] Text area (`TextAreaUI`): themed multiline text input.
- [x] Editor pane (`EditorPaneUI`): accessible multiline contenteditable text editor.
- [x] Text pane (`TextPaneUI`): contenteditable rich text with accessible bold, italic, and underline controls.
- [x] Spinner (`SpinnerUI`): themed native number input with increment/decrement controls.

## Progress and scrolling

- [x] Slider (`SliderUI`): horizontal and vertical range stories, including tick marks.
- [x] Progress bar (`ProgressBarUI`): determinate and indeterminate native progress indicators.
- [x] Scroll bar (`ScrollBarUI`): native scrollbars with optional themed colors and forced-colors fallback.
- [x] Scroll pane (`ScrollPaneUI`): themed, keyboard-focusable scrollable container.
- [x] Viewport (`ViewportUI`): themed scrollable viewport, demonstrated by the scroll-pane story.

## Menus and toolbars

- [x] Menu bar (`MenuBarUI`): native navigation with keyboard-operable disclosure menus.
- [x] Menu (`MenuUI`): native disclosure menu and nested submenu.
- [x] Menu item (`MenuItemUI`): actionable native buttons within menus.
- [x] Checkbox menu item (`CheckBoxMenuItemUI`): native checkbox within a menu.
- [x] Radio menu item (`RadioButtonMenuItemUI`): native mutually exclusive choices within a menu.
- [x] Popup menu (`PopupMenuUI`): keyboard-operable disclosure menu for additional actions.
- [x] Popup menu separator (`PopupMenuSeparatorUI`): separator within the popup menu.
- [x] Separator (`SeparatorUI`): horizontal rule and vertical toolbar separator.
- [x] Toolbar (`ToolBarUI`): reusable, keyboard-tabbable group of controls.
- [x] Toolbar separator (`ToolBarSeparatorUI`): vertical separator in the toolbar story.
- [x] Tooltip (`ToolTipUI`): described tooltip shown on hover and keyboard focus.

## Data views

- [x] List (`ListUI`): native selectable list with focus and disabled states.
- [x] Tree (`TreeUI`): expandable project outline using native keyboard-operable disclosures.
- [x] Table (`TableUI`): themed table with sorting, selectable rows, and empty examples.
- [x] Table header (`TableHeaderUI`): header styling and accessible sorting.

## Choosers and dialogs

- [x] Color chooser (`ColorChooserUI`): themed native color input.
- [x] File chooser (`FileChooserUI`): themed file input using the browser-native picker.
- [x] Option pane (`OptionPaneUI`): accessible confirmation dialog and alert examples.

## Containers and windowing

- [x] Label (`LabelUI`): reusable label treatment and story.
- [x] Panel (`PanelUI`): reusable paper panel and bordered group.
- [x] Root pane (`RootPaneUI`): reusable application shell with header, content, and status regions.
- [x] Desktop pane (`DesktopPaneUI`): lightweight workspace for arranging a small number of open panels.
- [x] Desktop icon (`DesktopIconUI`): accessible restore control for a minimized panel.
- [x] Internal frame (`InternalFrameUI`): labeled window-like panel with minimize, maximize, restore, and close actions.
- [x] Split pane (`SplitPaneUI`): adjustable two-pane layout with a keyboard-operable range divider.
- [x] Tabbed pane (`TabbedPaneUI`): functional tabs with selection, roving focus, arrow keys, Home, and End.

## Reference-image follow-up

The images added in [`reference/`](../reference/) show additional compositions
and visual details beyond the delegate inventory. The checked controls above
remain baseline implementations; the unchecked items below are follow-up work,
not missing Swing delegates. Use original or appropriately licensed artwork,
and keep native browser behavior where an exact Swing replica would compromise
accessibility or browser security.

### Theme and shared controls

- [x] Compare the paper and blueprint palettes at desktop and mobile sizes:
  tune crumpled-paper texture, handwritten typography, irregular borders,
  yellow popup surfaces, and white-on-blue contrast without reducing
  readability or forced-colors support. References:
  [paper IDE](../reference/netbeans-collaboration.jpeg),
  [paper tree](../reference/paper-tree.jpeg),
  [blueprint table](../reference/swing-table.jpeg),
  [blueprint frames](../reference/blueprint-frames.jpeg).
- [x] Extend the button workbench's existing border, fill, padding, alignment,
  and disabled options with a text-position versus icon control and examples
  of enabled and disabled image buttons. Preserve visible keyboard focus.
  References: [enabled](../reference/enabled-image-buttons.jpeg),
  [disabled](../reference/disabled-image-buttons.jpeg).
- [x] Add slider examples with distinct major/minor ticks, endpoint labels,
  snap-to-tick steps, and disabled vertical and horizontal states; compare
  the triangular thumb treatment while preserving native range semantics.
  Reference: [slider demo](../reference/slider-demo.jpeg).
- [x] Improve the tree example with deeper expanded and collapsed branches,
  sketched connector lines, and a scrollable viewport; retain keyboard-operable
  disclosures and a visible selection. Reference:
  [tree demo](../reference/paper-tree.jpeg).
- [x] Add a scrollable long-options select example and assess the yellow
  popup, arrow, and scrollbar appearance against the reference. Native select
  popup rendering is browser-dependent; do not replace it without equivalent
  keyboard and assistive-technology support. Reference:
  [combo box demo](../reference/combo-box-demo.jpeg).
- [x] Add a progress example that starts and stops a simulated loading task,
  updates the progress indicator and button states, and shows scrolling text.
  The existing story demonstrates progress but not this complete workflow.
  Reference: [progress demo](../reference/progress-demo.jpeg).

### Composed demonstrations

- [x] Extend the table sample beyond its existing row selection, sorting,
  line visibility, spacing, and report preview: explore column selection and
  keyboard-accessible column reordering, configurable column sizing, and
  header/footer print settings. Include mixed text, color, and locally
  licensed image cells. Reference: [table demo](../reference/swing-table.jpeg).
- [x] Explore an optional desktop example with overlapping, resizable and
  repositionable internal frames, stacking order, and per-frame capabilities.
  Provide keyboard-accessible alternatives and retain the current responsive
  flowing workspace as the baseline. Reference:
  [internal frames](../reference/blueprint-frames.jpeg).
- [x] Create an IDE-style sample combining nested split panes, side and bottom
  tool panels, icon toolbars, tabs, a tree, scrolling content, and status
  areas. Include an options dialog with category navigation and grouped
  settings. These are web compositions, not a commitment to reproduce the host
  IDE or operating-system window chrome. References:
  [IDE with menu](../reference/intellij-ide.jpeg),
  [IDE panels](../reference/netbeans-collaboration.jpeg),
  [options dialog](../reference/netbeans-options.jpeg).
- [x] Add a file-selection workflow showing selected file metadata and a
  sketched surrounding toolbar or preview. Keep the actual file picker native:
  browsers do not expose the filesystem dialog for application styling.
  References: [file chooser](../reference/file-chooser.jpeg),
  [chooser toolbar detail](../reference/chooser-toolbar-detail.jpeg).

For each follow-up, add a story or sample with relevant interactive and
disabled states, keyboard checks, and an updated screenshot where applicable.

### Accessibility review

The changed sample pages and representative updated stories were reviewed in
Chromium using accessibility snapshots and accessible-name checks. Focus
visibility, labeled sliders, native disclosures/selects, status output, and
mobile overflow were checked; screen-reader testing and a second-browser
matrix remain follow-up QA rather than a claim of full assistive-technology
coverage.

## Remaining QA

The initial Chromium review is complete. Screen-reader testing and a broader
cross-browser matrix remain follow-up QA; the checklist above records the
implemented baseline and reference-inspired enhancements.

For each new control, add a Blazing Story and demonstrate its meaningful
interactive states, including disabled states where they apply. Update this
checklist as additional work is completed.

The desktop sample supports overlapping frames and explicit stacking controls,
but not pointer dragging. It remains a lightweight web workspace rather than
a full desktop emulation. The rich-text example supports a small set of inline
formatting actions and does not provide persistence or a general-purpose
document editor.
