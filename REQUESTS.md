# User Requests Summary

## 1. Fix compile errors
- `Utf8ToWide` scoping (qualified as `qldoc::Utf8ToWide`)
- `std::min`/`std::max` type mismatches (cast `LONG` to `int`)
- Nonexistent `MF_MEDIA_ENGINE_INIT_PARAMS` / `SetVideoWindow` replaced with attribute-based `IMFMediaEngine` creation using `MF_MEDIA_ENGINE_CALLBACK` and `MF_MEDIA_ENGINE_PLAYBACK_HWND`
- `GetCurrentTime` signature (returns `double`, not out-param)

## 2. Video/audio preview doesn't play at all
- Auto-play on `MF_MEDIA_ENGINE_EVENT_LOADEDMETADATA`
- Start position timer and mark playing
- Added `Wh_Log` diagnostics for engine creation/failure

## 3. PDFs only show metadata
- First tried routing PDFs through the embedded `IWebBrowser2` (user request)
- Reverted to the system preview handler (`LoadPdfPreview`) since the IE control doesn't render PDFs on most machines
- Added `Wh_Log` diagnostics for handler unavailability

## 4. Modern, macOS-like glassmorphic design
- Panel already uses DWM acrylic (glass) with rounded corners
- Redesigned media transport controls:
  - Circular accent play button with `▶`/`⏸` glyphs
  - Thin accent seek bar with thumb dot
  - Dim time display (left of play button)
  - Thin accent volume slider with `Vol`/`Mute` (right)
  - All themed to Windows accent color

## 5. Audio preview as a rotating CD
- Vinyl disc with concentric grooves
- Rotating highlight stripe (advances while playing, holds when paused)
- Album art (or accent-colored label) clipped to center
- Center hole
- Transport controls below the disc

## 6. Markdown preview like Obsidian
- Rewrote converter with a block-level parser:
  - Headings (h1-h6), paragraphs, horizontal rules
  - Fenced code blocks, inline code
  - Bold, italic
  - Unordered/ordered lists, task checkboxes (`[ ]`/`[x]`)
  - Blockquotes
- Obsidian-inspired stylesheet:
  - Dark/light aware via `prefers-color-scheme`
  - Clean typography, centered 820px column
  - Styled headings with bottom borders
  - Code blocks with background
  - Tables, links, images
- Text-preview fallback if embedded browser fails

## 7. Embedded browser hosting fix (markdown + HTML)
- Replaced broken `IOleObject`/`DoVerb(OLEIVERB_INPLACEACTIVATE)` with `nullptr` client site
- Now creates `IWebBrowser2` directly, sets visible, navigates, gets HWND via `get_HWND`, `SetParent` into panel, sizes with `SetWindowPos`
- `ClearHtmlPreview`/`LayoutPanelContent` updated to use `htmlWindow` instead of `htmlOle`

## Notes
- All changes are in `windows-quick-look.wh.cpp` (working tree, unstaged)
- Cannot build/test on Linux (no Windows SDK/mingw)
- Universal PDF rendering and full macOS-style redesign would require Windows-side build/test cycles
- Added `Wh_Log` diagnostics throughout for media engine, PDF handler, and markdown browser failures
