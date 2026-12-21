# BlockShade

A Visual Studio extension that shades nested code blocks, inspired by Blockman for VS Code.
Each multi-line `{ }`, `( )` and `[ ]` block gets a rounded box behind it. Every nesting depth has
its own background and border colour, which you set as hex codes.

![BlockShade in Visual Studio](docs/screenshot.jpg)

Supports C# for now. JavaScript and TypeScript are planned next.

## Requirements

- Visual Studio 2022 (17.14 or later) or Visual Studio 2026, with the **Visual Studio extension development** workload.

## Run it

1. Open `BlockShade.sln` in Visual Studio.
2. Press **F5**. A second Visual Studio (the "Experimental Instance") starts with the extension loaded.
3. Open any C# file in that instance.

To install it into your normal Visual Studio, build in **Release** and double-click
`src\BlockShade\bin\Release\BlockShade.vsix`.

## Settings

**Tools > Options > BlockShade > General**

| Setting | What it does |
| --- | --- |
| Enabled | Turns shading on or off. |
| Shade ( ) blocks / Shade [ ] blocks | Whether multi-line parentheses and square brackets get boxes too. |
| Right edge | `FitContent` ends each box after its longest line. `EditorEdge` stretches boxes to the editor's right edge. |
| Corner radius, Border thickness | Box shape, in pixels. |
| Depth 1 to Depth 10 background / border | Colours for each nesting level. Depth 1 is the outermost block. Deeper blocks start again at depth 1. |

Colours are hex: `#RGB`, `#RRGGBB`, or `#RRGGBBAA` with alpha last (as in CSS and Blockman).
Leave a colour empty for no fill or no border.

## Layout

- `src/BlockShade/Blocks` finds blocks: a small C# lexer that skips comments and strings, then works out nesting, indentation and widths.
- `src/BlockShade/Rendering` draws the boxes on an editor layer behind the text.
- `src/BlockShade/Options` holds the settings and the Tools > Options page.
