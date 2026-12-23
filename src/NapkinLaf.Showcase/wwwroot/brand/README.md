# Napkin UI brand assets

- `logo.svg` — horizontal wordmark for documentation and project pages.
- `icon.svg` — square paper/checkmark mark used as the app favicon.
- `icon-32.png`, `icon-192.png`, and `icon-512.png` — raster icon sizes for browser
  and device contexts; the app references the 192 px touch icon.
- `site.webmanifest` — app name, theme colors, and installable icon metadata.
- `social-preview.svg` — editable 1200 × 630 Open Graph/Twitter preview source.
- `social-preview.png` — rendered 1200 × 630 preview referenced by the app metadata.

The artwork uses the project palette and bundled Patrick Hand typeface. Keep
the SVG and PNG social previews in sync when changing the preview design. For
GitHub repository social previews, upload `social-preview.png` in the
repository's Social preview settings.

The editable social preview loads the font from the component library's
`_content/NapkinLaf.Components/fonts/` URL when served by the app. For offline
editing, install the font from `src/NapkinLaf.Components/wwwroot/fonts/`.
