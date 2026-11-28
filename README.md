<div align="center">

# Windows-Quick-Look For Windhawk

A native Windows-Quick-Look preview for Windows File Explorer, packed as a [Windhawk](https://windhawk.net) mod.

Initially forked from [David Ravelo](https://github.com/DavidRaveloU) (DavidRaveloU).

Select a file or a folder and press **Space**. That is the whole idea.

<br>

<a href="https://github.com/DavidRaveloU/Quick-Look-Windhawk/blob/main/LICENSE">
  <img src="https://img.shields.io/badge/License-MIT-blue.svg" alt="License: MIT">
</a>
<a href="https://github.com/DavidRaveloU/Quick-Look-Windhawk/blob/main/version.json">
  <img src="https://img.shields.io/badge/dynamic/json?url=https://raw.githubusercontent.com/DavidRaveloU/Quick-Look-Windhawk/main/version.json&query=%24.version&label=version&prefix=v&color=informational&cacheSeconds=300" alt="Version">
</a>
<a href="https://www.microsoft.com/windows">
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6" alt="Platform: Windows 10/11">
</a>
<a href="https://windhawk.net">
  <img src="https://img.shields.io/badge/Windhawk-mod-orange" alt="Windhawk mod">
</a>

</div>

Windows-Quick-Look opens a floating preview window over File Explorer and previews whatever is
selected. It is a popup window with rounded corners and an acrylic backdrop, so it stays on top of the
Explorer window instead of being docked inside it.

Folders open with **Explorer's own file list**, not a copy: the same icons, columns, sorting, view modes
and scrollbars. Text, images, video, audio, PDF, Word, Excel, PowerPoint, archives and everything else
have their own preview or a proper fallback. Nothing runs on a timer in the background, and nothing that
touches the disk ever blocks Explorer.

## Highlights

- **A window, not a panel.** Space opens it, Space or Esc closes it, with a close button for the
  mouse. It floats above Explorer with rounded corners and an acrylic backdrop.
- **Folders, with Explorer's own list.** The preview hosts a real Explorer browser, so icons, columns,
  sorting, grouping and the Details / List / Icons view modes are Explorer's. A view dropdown in the
  header switches between Details, List, Small, Medium, Large and Extra Large icons.
- **A real filter, at the same level.** In a folder preview, typing in the filter box shows only the
  matching direct children, with their original columns, and clearing it brings the folder back. No
  subfolder is ever searched. Archives have no filter: the shell's own archive view cannot be narrowed
  without a namespace of our own.
- **Text and code, detected by content.** No extension list: a file is text when its bytes say so, so
  `.ahk`, `.psd1`, `.config`, extensionless files and anything else just work. UTF-8, UTF-16 LE/BE and the
  ANSI code page are decoded, and the footer reports which one was used, the size and the line count.
- **An editor-style toolbar.** Word wrap, line numbers (a wrapped continuation keeps its number once), a
  whitespace inspector that draws spaces as dim dots, and alternating row colors. The four toggles are
  remembered if you want them remembered, and the defaults are settings.
- **Search inside the file.** The same filter box keeps only the matching lines, each with its original
  line number, and highlights every match with your Windows accent color.
- **Documents without Office.** Word, Excel, PowerPoint, RTF and OpenDocument files are opened as a zip
  of XML parts and reduced to their text, so they preview instantly even when Office is not installed.
  Old binary `.doc`, `.xls` and `.ppt` files use the Windows preview handler when one is registered.
- **Images, video and audio.** Images are decoded at full resolution, videos show a frame and audio shows
  its album art, both through the same still-image providers Windows uses.
- **PDF.** Rendered by the Windows PDF preview handler, the same component Explorer's preview pane uses,
  hosted inside the panel. Zoom and scroll belong to the handler.
- **Archives.** A `.zip` (and any format the shell exposes as a folder) lists its contents in the native
  list. Formats with no shell namespace fall back to the properties view.
- **A fallback that still helps.** Anything else shows the real file icon plus its type, size, modified
  date and full path.
- **Colors that follow Windows.** The panel follows the Windows light or dark app mode, and its text
  color depends only on that mode, so it never changes with what is behind a Mica or blur window. The
  background is Explorer's own surface, so a glass effect covers the panel like the rest of the
  window, in dark and in light mode. The accent comes from Windows itself.
- **Explorer never freezes.** Listing a folder, reading a file, decoding an image, building a thumbnail or
  checking a cloud placeholder all run on worker threads. The panel opens at once with a loading state,
  a new selection cancels the previous load, and a file that is only a cloud placeholder is never
  downloaded just to be previewed.

## Install

1. Install [Windhawk](https://windhawk.net) (Windows 10 or 11).
2. In Windhawk open **Mods** → **Create a new mod**, paste the contents of
   [`windows-quick-look.wh.cpp`](windows-quick-look.wh.cpp) in place of the editor contents and save.
3. Select a file or folder in File Explorer and press **Space**.

Windows-Quick-Look is an **injected** mod: it runs inside `explorer.exe`, which is what lets the panel be a real
child of the window instead of a window that follows it.

## Keys

| Key | Action |
| --- | --- |
| **Space** | Open or close the preview |
| **Esc** | Close the preview |
| **Click the close button** | Close the preview with the mouse |
| **Shift + wheel** | Scroll a text preview sideways when word wrap is off |
| **Mouse wheel / drag the bars** | Scroll the preview |
| **Double click an image** | Switch between fit and 100% |
| **Wheel / drag a zoomed image** | Scroll it, or pan it with the mouse (Shift for sideways) |

## Settings

| Setting | Default | What it does |
| --- | --- | --- |
| Shrink columns to fit the panel | On | Shrinks the file view and scales the Details columns to the space left by the panel. Turn it off to overlay the panel instead. |
| Remember the text preview options | On | Keeps wrap, line numbers, whitespace dots and alternating rows as you left them for the next window or session. |
| Line numbers by default | Off | The gutter used when the options are not remembered. |
| Alternating rows by default | Off | The alternating row color used when the options are not remembered. |

## What each file shows

| Selection | Preview |
| --- | --- |
| Folder | Explorer's native list, with a view dropdown, a name filter and file/folder counts |
| Text, code, config, logs, CSV, HTML | Text with wrap, line numbers, whitespace dots, alternating rows and in-file search; HTML is rendered |
| Markdown | Rendered as HTML in an embedded browser |
| Word, Excel, PowerPoint, RTF, OpenDocument | Rich preview handler when available, otherwise the document text |
| Old `.doc`, `.xls`, `.ppt` | The Windows preview handler when one is installed, otherwise the properties view |
| Images (`png`, `jpg`, `gif`, `bmp`, `tif`, `ico`, `webp`, `svg`…) | The decoded image, fitted to the panel |
| Video and audio | A registered preview handler when one is available, otherwise a frame or the album art |
| PDF | The Windows PDF preview handler, hosted in the panel |
| Archives (`.zip`, and formats with a shell namespace) | The archive contents in the native list |
| Fonts (`.ttf`, `.otf`, `.woff`, `.woff2`) | A pangram waterfall at multiple sizes |
| E-books (`.epub`) | The book text |
| Anything else | The real file icon with type, size, modified date and path |

## How it behaves

- **The panel never navigates.** Double-clicking a folder inside the preview opens its **Properties**;
  it does not enter it. Windows-Quick-Look is a preview, not a file manager.
- **Single click selects.** A double click on empty space does nothing.
- **Cloud files are left alone.** A file that is only a placeholder is not downloaded to be previewed.
- **Text is capped.** A text preview reads the first 200 KB and says so in the footer.

## Troubleshooting

- **Space does nothing.** The panel only opens when the file list itself has the focus, so a pending
  rename, an address bar edit or the search box is never hijacked. Click the file list and try again.
- **Something looks wrong.** Turn on the Windhawk log for this mod (Advanced tab), reproduce it and
  attach the log to the issue. It is off by default because it adds a line for every step.
- **A document shows only text.** That is by design: modern Office and OpenDocument files are read as
  text, so layout, images and colors are not part of the preview.

## Contributing

Bug reports, fixes and new features are welcome. Open an issue with your Windows build, mod version,
steps to reproduce, and (if visual) a screenshot or short clip.

For pull requests:
- Fork and branch from `main`.
- Keep changes focused: one bug or feature per PR.
- Edit `windows-quick-look.wh.cpp` only unless docs are needed.
- Build/test on Windows before submitting.
- Do not change `@version` or `version.json`; the maintainer sets those.

Be respectful and follow the code of conduct.

## License

Released under the **MIT License**. See [`LICENSE`](LICENSE).
The inflate code that reads Word and OpenDocument files is derived from zlib's `puff.c` and keeps its
zlib license notice in the source.

Copyright (c) 2026-present Ziad Khaled.

## WinUI 3 port — features that cannot be preserved

The standalone app runs out-of-process and never injects into Explorer. The following signature features of the injected mod are impossible from an external process and are intentionally not reproduced:

- **Column reflow** (shrinking Explorer's file list to make room for the panel) — impossible without injection. The panel floats over/next to Explorer instead of resizing it.
- **Child window parenting** — cross-process parent/child was broken since Vista. The panel is a separate top-level window with `WS_POPUP` styling; `WS_EX_TOOLWINDOW` + `WS_EX_NOACTIVATE` keep it out of Alt+Tab.
- **Swallowing Space only when Explorer is focused** — `WH_KEYBOARD_LL` is global. The filter (foreground window class + focused child class) makes it effectively Explorer-only, but a race is possible.
- **Live theme sync with Explorer's per-window accent** — WinUI reads the system accent via `UISettings`; Explorer's per-window accent may differ.

Future contributors should not reopen the injection approach.
