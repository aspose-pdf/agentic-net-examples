---
name: annotations
description: C# examples for annotations using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - annotations

> **Annotations** in PDF using C# / .NET -- **160** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **annotations** category.
This folder contains standalone C# examples for annotations operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **annotations**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (160/160 files) ← category-specific
- `using Aspose.Pdf.Annotations;` (152/160 files) ← category-specific
- `using Aspose.Pdf.Text;` (23/160 files)
- `using Aspose.Pdf.Drawing;` (2/160 files)
- `using Aspose.Pdf.Forms;` (1/160 files)
- `using Aspose.Pdf.Tagged;` (1/160 files)
- `using System;` (160/160 files)
- `using System.IO;` (160/160 files)
- `using System.Drawing;` (17/160 files)
- `using System.Text;` (10/160 files)
- `using System.Collections.Generic;` (7/160 files)
- `using System.Reflection;` (3/160 files)
- `using System.Linq;` (2/160 files)
- `using System.Text.Json;` (1/160 files)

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
| [add-3d-annotation-to-pdf-page](./add-3d-annotation-to-pdf-page.cs) | Add 3D Model Annotation to PDF Page 21 | `Document`, `Rectangle`, `PDF3DContent` | Demonstrates loading a PDF with Aspose.Pdf, creating a PDF3DArtwork with lighting and render sett... |
| [add-3d-annotation-with-custom-lighting](./add-3d-annotation-with-custom-lighting.cs) | Add 3D Annotation with Custom Lighting to PDF Page | `Document`, `Page`, `PDF3DContent` | Demonstrates loading a PDF, creating a PDF3DAnnotation with a custom lighting scheme and render m... |
| [add-3d-u3d-annotation-to-pdf](./add-3d-u3d-annotation-to-pdf.cs) | Add 3D Annotation Placeholder to PDF Page | `Document`, `Page`, `Rectangle` | Loads a PDF, verifies that page 7 exists, and adds a square annotation as a placeholder for a 3‑D... |
| [add-blue-text-watermark-to-pdf-page-15](./add-blue-text-watermark-to-pdf-page-15.cs) | Add Blue Text Watermark to Page 15 of a PDF | `Document`, `Page`, `WatermarkAnnotation` | Demonstrates loading a PDF, creating a WatermarkAnnotation with 24‑point blue text on page 15, an... |
| [add-blue-underline-annotation](./add-blue-underline-annotation.cs) | Add Blue Underline Annotation to PDF | `Document`, `UnderlineAnnotation`, `Rectangle` | Demonstrates loading a PDF, creating an UnderlineAnnotation with a title and blue color, adding i... |
| [add-caret-annotation-to-pdf](./add-caret-annotation-to-pdf.cs) | Add Red Caret Annotation to PDF Page | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a red caret annotation titled "Note" on the first page, and ... |
| [add-caret-annotations-to-multiple-pdf-pages](./add-caret-annotations-to-multiple-pdf-pages.cs) | Add Caret Annotations with Titles to PDF Pages | `Document`, `Page`, `CaretAnnotation` | Demonstrates loading a PDF, creating three CaretAnnotation objects with distinct titles on pages ... |
| [add-centered-freetext-annotation__v2](./add-centered-freetext-annotation__v2.cs) | Add Center-Aligned FreeText Annotation to PDF | `Document`, `Page`, `Rectangle` | Shows how to create a FreeText annotation with centered text, configure its appearance, add it to... |
| [add-circle-annotation-to-pdf](./add-circle-annotation-to-pdf.cs) | Add Circle Annotation to PDF | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a red circle annotation with 60% opacity at a specified posi... |
| [add-circle-annotation-with-popup-note](./add-circle-annotation-with-popup-note.cs) | Add Circle Annotation with Popup Note to PDF | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a CircleAnnotation, attaching a PopupAnnotation as a note to... |
| [add-circle-annotation-with-popup](./add-circle-annotation-with-popup.cs) | Add Circle Annotation with Popup Note to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to load a PDF, create a circle annotation with a light gray interior and 40% opa... |
| [add-comment-text-annotation-to-pdf](./add-comment-text-annotation-to-pdf.cs) | Add Comment Text Annotation to PDF | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a TextAnnotation with the Comment icon, adding it to a page,... |
| [add-custom-annotation-to-pdf-page-7](./add-custom-annotation-to-pdf-page-7.cs) | Add Custom FreeText Annotation to Page 7 | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a FreeText annotation with custom appearance and border, att... |
| [add-dashed-border-to-link-annotation](./add-dashed-border-to-link-annotation.cs) | Create Link Annotation with Dashed Border | `Document`, `Page`, `Rectangle` | Loads a PDF, adds a link annotation with a URI action, sets its border to a dashed style using a ... |
| [add-delete-link-annotation](./add-delete-link-annotation.cs) | Add and Remove Link Annotation in PDF | `Document`, `Page`, `Rectangle` | Shows how to load a PDF, create a link annotation that opens a URL, add it to a page, delete it b... |
| [add-diagonal-line-annotation](./add-diagonal-line-annotation.cs) | Add Diagonal Line Annotation with Arrow to PDF | `Document`, `Page`, `Rectangle` | Loads an existing PDF, creates a line annotation from (50,50) to (400,400) with an open arrow at ... |
| [add-embedded-media-summary-annotation](./add-embedded-media-summary-annotation.cs) | Add Media Summary FreeTextAnnotation to PDF | `Document`, `FileSpecification`, `FreeTextAnnotation` | Loads a PDF, extracts information about embedded media files, creates a textual summary, and adds... |
| [add-figure-and-rich-media-annotation](./add-figure-and-rich-media-annotation.cs) | Add Figure and Multimedia Annotations to PDF Page | `Document`, `Page`, `StampAnnotation` | Demonstrates loading a PDF, placing a stamp (figure) annotation with an image, adding a file‑atta... |
| [add-figure-annotation-export-xfdf](./add-figure-annotation-export-xfdf.cs) | Export Figure Annotation to XFDF and Save PDF | `Document`, `Page`, `Rectangle` | Loads a PDF, adds a square figure annotation, exports all annotations to XFDF using a MemoryStrea... |
| [add-figure-annotation-to-pdf-page-3](./add-figure-annotation-to-pdf-page-3.cs) | Add Rectangle Annotation to PDF Page 3 | `Document`, `Rectangle`, `SquareAnnotation` | Demonstrates loading a PDF, creating a square (rectangle) figure annotation on page 3, and saving... |
| [add-freetext-annotation-at-text-position](./add-freetext-annotation-at-text-position.cs) | Add FreeText Annotation Using TextFragmentAbsorber | `Document`, `TextFragmentAbsorber`, `TextFragment` | Shows how to locate specific text in a PDF with TextFragmentAbsorber, create a FreeTextAnnotation... |
| [add-freetext-annotation-default-appearance](./add-freetext-annotation-default-appearance.cs) | Add FreeText Annotation with Custom Appearance to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a FreeTextAnnotation, set its DefaultAppearance (font, size, color), c... |
| [add-freetext-callout-annotation-xfdf](./add-freetext-callout-annotation-xfdf.cs) | Create FreeText Callout Annotation via XFDF | `Document`, `Add`, `ImportAnnotationsFromXfdf` | Demonstrates how to build an XFDF string that defines a FreeText annotation with a callout line, ... |
| [add-goto-link-annotation-dashed-border](./add-goto-link-annotation-dashed-border.cs) | Add GoTo Link Annotation with Dashed Border to PDF | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a link annotation that navigates to another page using GoToA... |
| [add-goto-link-annotation-to-pdf](./add-goto-link-annotation-to-pdf.cs) | Add Link Annotation with GoTo Action to PDF | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a link annotation on the first page that navigates to page 2... |
| [add-goto-link-annotation-xyz-destination](./add-goto-link-annotation-xyz-destination.cs) | Add Link Annotation with XYZ Destination and 150% Zoom | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a LinkAnnotation that uses a GoToAction with an XYZExplicitD... |
| [add-hidden-caret-annotation-to-pdf-page-4](./add-hidden-caret-annotation-to-pdf-page-4.cs) | Add Hidden Caret Annotation to PDF Page | `Document`, `Page`, `Rectangle` | Shows how to load a PDF, create a hidden caret annotation with a subject on page 4, add it to the... |
| [add-highlight-annotation-export-xfdf](./add-highlight-annotation-export-xfdf.cs) | Add Highlight Annotation and Export Annotations to XFDF | `Document`, `HighlightAnnotation`, `Rectangle` | Loads a PDF, adds a yellow highlight annotation on the first page, exports all annotations to XFD... |
| [add-highlight-annotation-export-xfdf__v2](./add-highlight-annotation-export-xfdf__v2.cs) | Add Highlight Annotation and Export to XFDF | `Document`, `Page`, `HighlightAnnotation` | Demonstrates loading a PDF, creating a yellow highlight annotation on the first page, exporting a... |
| [add-highlight-annotation-to-pdf](./add-highlight-annotation-to-pdf.cs) | Add Highlight Annotation with Custom Color to PDF | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a HighlightAnnotation with a title and custom orange color, ... |
| ... | | | *and 130 more files* |

## Category Statistics
- Total examples: 160

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.AnnotationCollection`
- `Aspose.Pdf.AnnotationCollection.Delete`
- `Aspose.Pdf.Annotations.Annotation`
- `Aspose.Pdf.Annotations.AnnotationFlags`
- `Aspose.Pdf.Annotations.DefaultAppearance`
- `Aspose.Pdf.Annotations.FreeTextAnnotation`
- `Aspose.Pdf.Annotations.MarkupAnnotation`
- `Aspose.Pdf.Annotations.ScreenAnnotation`
- `Aspose.Pdf.Annotations.TextAnnotation`
- `Aspose.Pdf.Annotations.TextMarkupAnnotation`
- `Aspose.Pdf.Annotations.TextStyle`
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Document.Save`
- `Aspose.Pdf.Facades.PdfAnnotationEditor`
- `Aspose.Pdf.Facades.PdfAnnotationEditor.BindPdf`

### Rules
- BindPdf({input_pdf}) must be called on a PdfContentEditor instance before any annotation operations.
- CreateFreeText({rect}, {string_literal}, {int}) adds a free‑text annotation containing the given text to the specified page number within the bound document.
- Save({output_pdf}) persists all changes made to the PDF after annotation creation.
- Load a PDF document with {doc} = new Document({input_pdf});
- Create a screen annotation using {annotation} = new ScreenAnnotation({page}, {rect}, {string_literal}) where {string_literal} points to a .swf file.

### Warnings
- The rectangle coordinates are expressed in points relative to the page's origin (bottom‑left).
- Page numbers are 1‑based; passing an invalid page index will throw an exception.
- SWF (Flash) content may not be supported by all PDF viewers; ensure target environment can render it.
- The rectangle coordinates must be within the bounds of {page} to be visible.
- The exact class name for the annotations collection is assumed to be Aspose.Pdf.AnnotationCollection; verify against the library version.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for annotations patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-17 | Run: `20261217_201712_72b747`
<!-- AUTOGENERATED:END -->
