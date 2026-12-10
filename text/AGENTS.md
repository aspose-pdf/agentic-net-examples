---
name: text
description: C# examples for text using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - text

> **Text** in PDF using C# / .NET -- **121** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **text** category.
This folder contains standalone C# examples for text operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **text**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (121/121 files) ← category-specific
- `using Aspose.Pdf.Text;` (109/121 files) ← category-specific
- `using Aspose.Pdf.Annotations;` (8/121 files)
- `using Aspose.Pdf.Drawing;` (8/121 files)
- `using Aspose.Pdf.Forms;` (4/121 files)
- `using Aspose.Pdf.Operators;` (3/121 files)
- `using System;` (121/121 files)
- `using System.IO;` (121/121 files)
- `using System.Collections.Generic;` (1/121 files)
- `using System.Drawing;` (1/121 files)
- `using System.Linq;` (1/121 files)

## Common Code Pattern

Most files follow this pattern:

```csharp
using (Document doc = new Document("input.pdf"))
{
    // ... operations ...
    doc.Save("output.pdf");
}
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [add-absolute-floatingbox-to-pdf](./add-absolute-floatingbox-to-pdf.cs) | Add an Absolutely Positioned FloatingBox to a PDF | `Document`, `FloatingBox`, `ParagraphPositioningMode` | Loads an existing PDF, creates a FloatingBox with specified dimensions, positions it absolutely o... |
| [add-button-fields-over-text-fragments](./add-button-fields-over-text-fragments.cs) | Add Button Fields Over Text Fragments in PDF | `Document`, `TextFragmentAbsorber`, `TextFragment` | Loads a PDF, extracts each text fragment with its position, and creates a button field over the f... |
| [add-centered-floatingbox-to-pdf](./add-centered-floatingbox-to-pdf.cs) | Add Centered FloatingBox to PDF Page | `Document`, `Page`, `FloatingBox` | Demonstrates loading a PDF, creating a FloatingBox with centered vertical and horizontal alignmen... |
| [add-custom-font-text-to-pdf](./add-custom-font-text-to-pdf.cs) | Insert Text with Custom Font into PDF | `Document`, `TextFragment`, `FontRepository` | Loads an existing PDF, creates a TextFragment, sets its font and size, adds it to the first page,... |
| [add-custom-tabstops-to-textfragment](./add-custom-tabstops-to-textfragment.cs) | Add Custom TabStops to a TextFragment | `Document`, `Page`, `TabStops` | Loads an existing PDF, creates a TextFragment with custom TabStops to align tab‑separated columns... |
| [add-disclaimer-and-get-page-notifications](./add-disclaimer-and-get-page-notifications.cs) | Add Disclaimer and Retrieve Page Notifications | `Document`, `Page`, `TextFragment` | The example loads a PDF, adds a multi‑line disclaimer to the first page using a TextFragment, ret... |
| [add-endnote-to-pdf](./add-endnote-to-pdf.cs) | Add Endnote to PDF with Aspose.Pdf | `Document`, `Page`, `TextFragment` | Demonstrates loading a PDF, creating a TextFragment with an attached endnote, and saving the modi... |
| [add-floating-box-annotation-to-pdf](./add-floating-box-annotation-to-pdf.cs) | Add Floating Box Annotation to PDF | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a SquareAnnotation that acts as a floating box with custom s... |
| [add-floatingbox-absolute-position-pdf](./add-floatingbox-absolute-position-pdf.cs) | Add Absolutely Positioned FloatingBox to PDF | `Document`, `Page`, `TextFragment` | The example loads an existing PDF, creates a FloatingBox with absolute positioning, sets its left... |
| [add-floatingbox-background-color-to-pdf](./add-floatingbox-background-color-to-pdf.cs) | Add FloatingBox with Background Color to PDF | `Document`, `Page`, `FloatingBox` | Loads an existing PDF, creates a FloatingBox with a light gray background and black border, adds ... |
| [add-floatingbox-background-color](./add-floatingbox-background-color.cs) | Add FloatingBox with Background Color and Vertical Alignment... | `Document`, `Page`, `FloatingBox` | The example loads an existing PDF, creates a FloatingBox with a light‑gray background and centere... |
| [add-floatingbox-with-two-columns-to-pdf](./add-floatingbox-with-two-columns-to-pdf.cs) | Create a Centered FloatingBox with a Two-Column Table in PDF | `Document`, `Page`, `FloatingBox` | Loads an existing PDF, adds a centered FloatingBox containing a two‑column table, and saves the u... |
| [add-footnote-to-pdf](./add-footnote-to-pdf.cs) | Add Footnote to PDF Document | `Document`, `Page`, `TextFragment` | Demonstrates loading a PDF, creating a TextFragment with an attached footnote (Note), and saving ... |
| [add-footnote-with-image-and-table](./add-footnote-with-image-and-table.cs) | Add Footnote with Image and Table to PDF | `Document`, `Page`, `FloatingBox` | Demonstrates loading a PDF, creating a floating box as a footnote, and inserting a text fragment,... |
| [add-freetext-annotation-with-border](./add-freetext-annotation-with-border.cs) | Add FreeText Annotation with Border to PDF | `Document`, `Page`, `Rectangle` | The example loads an existing PDF, creates a FreeText annotation with custom appearance and a rec... |
| [add-hyperlink-to-pdf-using-textsegment](./add-hyperlink-to-pdf-using-textsegment.cs) | Add Hyperlink to PDF Using TextSegment | `Document`, `Page`, `TextSegment` | The example loads an existing PDF, creates a TextSegment containing a web hyperlink, places it on... |
| [add-image-to-pdf-footnote](./add-image-to-pdf-footnote.cs) | Add Image to PDF Footnote | `Document`, `TextFragmentAbsorber`, `TextFragment` | Loads a PDF, locates the first footnote using TextFragmentAbsorber, inserts an image into the foo... |
| [add-indented-textfragment-to-pdf](./add-indented-textfragment-to-pdf.cs) | Add Indented TextFragment to PDF | `Document`, `Page`, `TextFragment` | Demonstrates loading a PDF, creating a TextFragment with subsequent line indentation (using line ... |
| [add-invisible-button-hideaction](./add-invisible-button-hideaction.cs) | Add Invisible Button with HideAction to PDF | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, placing an invisible ButtonField over a text block, assigning a HideA... |
| [add-invisible-text-and-get-coordinates](./add-invisible-text-and-get-coordinates.cs) | Add Invisible Text to a PDF and Retrieve Its Coordinates | `Document`, `Page`, `TextFragment` | Demonstrates how to insert an invisible TextFragment into a PDF, save the document, then search f... |
| [add-link-annotations-to-search-term](./add-link-annotations-to-search-term.cs) | Add Link Annotations to Search Term in PDF | `Document`, `TextFragmentAbsorber`, `TextSearchOptions` | Loads a PDF, searches for the phrase "Summary", draws a visible rectangle around each occurrence ... |
| [add-multi-line-text-fragment-to-pdf](./add-multi-line-text-fragment-to-pdf.cs) | Add Multi-Line Text Fragment to PDF | `Document`, `Page`, `TextFragment` | Loads an existing PDF, creates a TextFragment with newline characters to form a multi-line paragr... |
| [add-multiline-paragraph-to-pdf](./add-multiline-paragraph-to-pdf.cs) | Add Multiline Paragraph to PDF | `Document`, `Page`, `TextFragment` | Loads an existing PDF, creates a TextFragment with multiple lines, adds it to the first page, and... |
| [add-multiple-text-segments-to-pdf](./add-multiple-text-segments-to-pdf.cs) | Add Multiple Text Segments to a PDF with TextFragment | `Document`, `TextFragment`, `TextSegment` | Demonstrates loading a PDF, creating a TextFragment containing several TextSegments with differen... |
| [add-replaceable-symbol-footer-to-pdf-pages](./add-replaceable-symbol-footer-to-pdf-pages.cs) | Add Replaceable Symbol Footer to PDF Pages | `Document`, `Page`, `TextStamp` | Shows how to load a PDF with Aspose.Pdf, iterate through each page, add a TextStamp containing th... |
| [add-semi-transparent-blue-text](./add-semi-transparent-blue-text.cs) | Add Semi‑Transparent Blue Text to PDF | `Document`, `TextFragment`, `TextState` | Demonstrates loading a PDF, creating a TextFragment with a semi‑transparent blue fill color, posi... |
| [add-simulated-stroked-text-to-pdf](./add-simulated-stroked-text-to-pdf.cs) | Add Simulated Stroked Text to PDF | `Document`, `Page`, `TextFragment` | Loads an existing PDF, creates a TextFragment with a bold font and fill color to simulate a strok... |
| [add-strikeout-textfragment-to-pdf](./add-strikeout-textfragment-to-pdf.cs) | Add Strikeout TextFragment to PDF | `Document`, `Page`, `TextFragment` | Demonstrates loading a PDF with Aspose.Pdf, creating a TextFragment with strike‑out formatting, p... |
| [add-styled-text-with-embedded-otf-font](./add-styled-text-with-embedded-otf-font.cs) | Add Styled Text with Embedded OTF Font to PDF | `Document`, `OpenFont`, `Font` | Demonstrates loading a PDF, embedding a custom OTF font, applying it to a TextFragment with styli... |
| [add-tab-stops-to-textfragment](./add-tab-stops-to-textfragment.cs) | Add Tab Stops to a TextFragment in a PDF | `Document`, `TabStops`, `TabStop` | Demonstrates loading a PDF, defining TabStops with alignment and leader types, applying them to a... |
| ... | | | *and 91 more files* |

## Category Statistics
- Total examples: 121

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Cell`
- `Aspose.Pdf.Cell.ColSpan`
- `Aspose.Pdf.Cell.Paragraphs`
- `Aspose.Pdf.Cell.VerticalAlignment`
- `Aspose.Pdf.Color`
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Document.Save`
- `Aspose.Pdf.Drawing.GradientAxialShading`
- `Aspose.Pdf.HtmlFragment`
- `Aspose.Pdf.Image`
- `Aspose.Pdf.MarginInfo`
- `Aspose.Pdf.Page`
- `Aspose.Pdf.PageCollection`
- `Aspose.Pdf.Rectangle`
- `Aspose.Pdf.Row`

### Rules
- Create a new Document instance ({doc}) and add a blank Page ({page}) using {doc}.Pages.Add().
- Instantiate an HtmlFragment ({html_fragment}) with an HTML string ({string_literal}) and insert it into the page via {page}.Paragraphs.Add({html_fragment}).
- Persist the PDF by calling {doc}.Save({output_pdf}).
- Create a new {doc} (Aspose.Pdf.Document) and add a {page} (Aspose.Pdf.Page) via doc.Pages.Add().
- Instantiate an {html_fragment} (Aspose.Pdf.Text.HtmlFragment) with an HTML {string_literal} and add it to the page using page.Paragraphs.Add({html_fragment}).

### Warnings
- The example assumes the Aspose.Pdf namespace is imported and the library is referenced.
- HtmlFragment requires well‑formed HTML; malformed markup may cause rendering issues.
- Margin values are in points; setting a large top margin (e.g., 400) may place the content outside the visible page area.
- HtmlFragment supports only a subset of HTML/CSS; complex layouts may not render as expected.
- SubsequentLinesIndent affects only lines that wrap within the same TextFragment; separate TextFragments are treated as separate paragraphs and will not inherit the indent.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for text patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-10 | Run: `20261210_104046_b01ba6`
<!-- AUTOGENERATED:END -->
