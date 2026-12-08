---
name: stamps
description: C# examples for stamps using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - stamps

> **Stamps** in PDF using C# / .NET -- **182** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **stamps** category.
This folder contains standalone C# examples for stamps operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **stamps**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (182/182 files) ← category-specific
- `using Aspose.Pdf.Text;` (55/182 files)
- `using Aspose.Pdf.Annotations;` (44/182 files)
- `using Aspose.Pdf.Drawing;` (11/182 files)
- `using Aspose.Pdf.Devices;` (3/182 files)
- `using Aspose.Pdf.Facades;` (1/182 files)
- `using System;` (182/182 files)
- `using System.IO;` (181/182 files)
- `using System.Drawing.Imaging;` (1/182 files)
- `using System.Linq;` (1/182 files)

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
| [add-and-move-page-stamp](./add-and-move-page-stamp.cs) | Add and Move a Page Stamp in a PDF | `Document`, `StampAnnotation`, `Rectangle` | Demonstrates how to load a PDF, add a StampAnnotation to page 8, save the document, then reload i... |
| [add-and-move-pdfpage-stamp-page7](./add-and-move-pdfpage-stamp-page7.cs) | Add and Move a PdfPageStamp on Page 7 | `Document`, `PdfPageStamp`, `StampAnnotation` | The example creates a one‑page PDF to use as a stamp, adds a PdfPageStamp to page 7 of an existin... |
| [add-and-reposition-image-stamp](./add-and-reposition-image-stamp.cs) | Add and Reposition Image Stamp on PDF Page | `Document`, `ImageStamp`, `AddStamp` | Shows how to load a PDF, add an image stamp to a specific page, assign an identifier to the stamp... |
| [add-and-reposition-text-stamp](./add-and-reposition-text-stamp.cs) | Add and Reposition a Text Stamp on a PDF Page | `Document`, `TextStamp`, `AddStamp` | The example loads a PDF, adds a TextStamp to page 10, saves a temporary file, then reopens it to ... |
| [add-auto-adjust-text-stamp-to-pdf-page](./add-auto-adjust-text-stamp-to-pdf-page.cs) | Add Auto-Adjusting Text Stamp to PDF Page | `Document`, `TextStamp`, `TextState` | Loads a PDF, creates a TextStamp with AutoAdjustFontSizeToFitStampRectangle enabled and a base fo... |
| [add-auto-adjusting-text-stamp-to-pdf-page](./add-auto-adjusting-text-stamp-to-pdf-page.cs) | Add Auto-Adjusting Text Stamp to PDF Page | `Document`, `Page`, `TextStamp` | Demonstrates loading a PDF, creating a TextStamp with auto‑adjust font size enabled, applying it ... |
| [add-auto-adjusting-text-stamp](./add-auto-adjusting-text-stamp.cs) | Add Auto‑Adjusting Text Stamp to PDF Page | `Document`, `TextStamp`, `TextState` | Shows how to load a PDF, create a TextStamp with AutoAdjustFontSizeToFitStampRectangle enabled an... |
| [add-auto-adjusting-text-stamp__v2](./add-auto-adjusting-text-stamp__v2.cs) | Add Auto‑Adjusting Text Stamp to PDF Page | `Document`, `TextStamp`, `TextState` | Shows how to load a PDF, create a TextStamp with AutoAdjustFontSizeToFitStampRectangle enabled (p... |
| [add-background-image-stamp-extract](./add-background-image-stamp-extract.cs) | Add Background Image Stamp and Extract It from a PDF | `Document`, `ImageStamp`, `AddStamp` | Demonstrates how to place an image stamp behind page content on a specific PDF page, save the doc... |
| [add-bold-text-stamp-to-pdf-page-2](./add-bold-text-stamp-to-pdf-page-2.cs) | Add Bold Text Stamp to PDF Page 2 | `Document`, `Save`, `Page` | Loads a PDF, creates a TextStamp with 24‑point bold font, centers it on the second page, and save... |
| [add-bold-text-stamp-to-pdf-page](./add-bold-text-stamp-to-pdf-page.cs) | Add Bold Text Stamp to PDF Page | `Document`, `TextStamp`, `TextState` | Demonstrates loading a PDF, creating a TextStamp with bold font and size 16, adding it to the fir... |
| [add-bold-text-stamp-to-pdf](./add-bold-text-stamp-to-pdf.cs) | Add Bold Text Stamp to PDF Page | `Document`, `TextStamp`, `TextState` | Demonstrates loading a PDF, creating a TextStamp with bold font, size 22, and black color, placin... |
| [add-centered-bold-textstamp](./add-centered-bold-textstamp.cs) | Add Centered Bold TextStamp to PDF Page | `Document`, `Page`, `TextStamp` | Shows how to load a PDF, create a TextStamp with bold 26‑point Arial text centered on the page, a... |
| [add-centered-bottom-text-stamp](./add-centered-bottom-text-stamp.cs) | Add Centered Bottom Text Stamp to PDF Page | `Document`, `Page`, `TextStamp` | Demonstrates loading a PDF, creating a TextStamp with Arial font, centering it horizontally and p... |
| [add-centered-multiline-text-stamp](./add-centered-multiline-text-stamp.cs) | Add Centered Multi-Line Text Stamp to PDF Page | `Document`, `Page`, `TextStamp` | Shows how to load a PDF, create a centered multi-line TextStamp on the second page, and save the ... |
| [add-centered-text-stamp-auto-font-size](./add-centered-text-stamp-auto-font-size.cs) | Add Centered Text Stamp with Auto Font Size to PDF Page | `Document`, `Page`, `TextStamp` | Demonstrates loading a PDF, creating a TextStamp with centered alignment and automatic font‑size ... |
| [add-centered-text-stamp-to-page](./add-centered-text-stamp-to-page.cs) | Add Centered Text Stamp to Specific PDF Page | `Document`, `TextStamp`, `HorizontalAlignment` | Shows how to load a PDF, create a TextStamp with center alignment, place it on page 4, and save t... |
| [add-centered-text-stamp-to-pdf-page-5](./add-centered-text-stamp-to-pdf-page-5.cs) | Add Centered Text Stamp to PDF Page 5 | `Document`, `TextStamp`, `FindFont` | Demonstrates loading a PDF, creating a TextStamp with centered alignment, Tahoma font size 20, ad... |
| [add-centered-text-stamp-to-pdf-page](./add-centered-text-stamp-to-pdf-page.cs) | Add Centered Text Stamp to PDF Page | `Document`, `TextStamp`, `FontRepository` | Demonstrates loading a PDF, creating a TextStamp with centered alignment, Arial font size 16, add... |
| [add-confidential-text-stamp__v2](./add-confidential-text-stamp__v2.cs) | Add Confidential Text Stamp to PDF Page | `Document`, `Page`, `TextStamp` | Demonstrates loading a PDF, creating a TextStamp with the text "Confidential" in Arial font, and ... |
| [add-external-pdf-stamp-to-page-7](./add-external-pdf-stamp-to-page-7.cs) | Add External PDF Stamp to Page 7 | `Document`, `Page`, `PdfPageStamp` | Demonstrates loading a PDF, creating a PdfPageStamp from another PDF, setting it as a foreground ... |
| [add-fill-text-stamp-to-pdf-page-2](./add-fill-text-stamp-to-pdf-page-2.cs) | Add Fill Text Stamp to PDF Page 2 | `Document`, `TextStamp`, `TextState` | Demonstrates loading a PDF, creating a TextStamp with fill rendering mode, setting font size and ... |
| [add-fill-text-stamp-to-pdf-page](./add-fill-text-stamp-to-pdf-page.cs) | Add Fill Text Stamp to PDF Page | `Document`, `TextStamp`, `TextState` | Demonstrates loading a PDF, creating a TextStamp with fill rendering, setting the font to "Courie... |
| [add-floating-box-with-background-image](./add-floating-box-with-background-image.cs) | Add Floating Box with Background Image to PDF Page | `Document`, `Page`, `FloatingBox` | Demonstrates loading a PDF, creating a FloatingBox with a background image, positioning it at (12... |
| [add-floatingbox-background-image-to-pdf-page](./add-floatingbox-background-image-to-pdf-page.cs) | Add FloatingBox with Background Image to PDF Page | `Document`, `Page`, `Image` | Demonstrates loading a PDF, creating a FloatingBox with a background image, placing it on page 4,... |
| [add-floatingbox-background-image-to-pdf-page4](./add-floatingbox-background-image-to-pdf-page4.cs) | Add FloatingBox with Background Image to PDF Page 4 | `Document`, `Page`, `Image` | The example opens an existing PDF, creates a 300 × 400 FloatingBox with a background image, posit... |
| [add-floatingbox-background-image-to-pdf-page__v2](./add-floatingbox-background-image-to-pdf-page__v2.cs) | Add FloatingBox with Background Image to PDF Page | `Document`, `Page`, `Image` | Demonstrates loading a PDF, creating a FloatingBox with a background image, positioning it at the... |
| [add-floatingbox-background-image-to-pdf-page__v3](./add-floatingbox-background-image-to-pdf-page__v3.cs) | Add FloatingBox with Background Image to PDF Page | `Document`, `Page`, `Image` | Loads a PDF, creates a 250 × 250 FloatingBox with a background image, places it on page 4, and sa... |
| [add-floatingbox-background-image-to-pdf-page__v4](./add-floatingbox-background-image-to-pdf-page__v4.cs) | Add FloatingBox with Background Image to PDF Page | `Document`, `Page`, `FloatingBox` | Demonstrates loading a PDF, creating a 350×350 FloatingBox with a background image, placing it on... |
| [add-floatingbox-background-image-to-pdf-page__v5](./add-floatingbox-background-image-to-pdf-page__v5.cs) | Add FloatingBox with Background Image to PDF Page | `Document`, `Page`, `FloatingBox` | Shows how to load a PDF, create an absolutely positioned FloatingBox with a background image, pla... |
| ... | | | *and 152 more files* |

## Category Statistics
- Total examples: 182

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Artifact`
- `Aspose.Pdf.Artifact.ArtifactSubtype`
- `Aspose.Pdf.BorderInfo`
- `Aspose.Pdf.BorderSide`
- `Aspose.Pdf.Cell`
- `Aspose.Pdf.Color`
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Facades.EncodingType`
- `Aspose.Pdf.Facades.FontStyle`
- `Aspose.Pdf.Facades.FormattedText`
- `Aspose.Pdf.Facades.NumberingStyle`
- `Aspose.Pdf.Facades.PdfFileInfo`
- `Aspose.Pdf.Facades.PdfFileStamp`
- `Aspose.Pdf.FloatingBox`
- `Aspose.Pdf.FormattedText`

### Rules
- Create a {header} = new Aspose.Pdf.HeaderFooter(); assign it to {page}.Header; add an Aspose.Pdf.Image with its File property set to a {string_literal} path, then add the image to {header}.Paragraphs.
- Create a {footer} = new Aspose.Pdf.HeaderFooter(); assign it to {page}.Footer; create a Aspose.Pdf.Text.TextFragment containing the page‑number placeholders (e.g., "Page: ($p of $P ) "), then add the fragment to {footer}.Paragraphs.
- After configuring header/footer, call {doc}.Save({output_pdf}); to write the result.
- Create a {doc} of type PdfFileStamp, call BindPdf({input_pdf}) to load the source PDF, optionally set StartingNumber = {int}, then invoke AddPageNumber(FormattedText({text_fragment}, {color}, {color}, {font}, {enum:EncodingType}, {bool}, {int}), {int}) to stamp all pages, finally Save({output_pdf}) and Close().
- To use a predefined numbering style, set PdfFileStamp.NumberingStyle = {enum:NumberingStyle} before calling AddPageNumber("#"), where "#" is the placeholder for the current page number; then Save({output_pdf}) and Close().

### Warnings
- The placeholders $p and $P are Aspose.PDF specific tokens for current page number and total pages; they must be used inside a TextFragment for automatic substitution.
- The overload AddPageNumber(formattedText, 0) uses a page index of 0 which in Aspose.PDF means "apply to all pages"; this behavior should be verified for future SDK versions.
- EncodingType.Winansi requires the System.Text namespace; ensure appropriate using directives are present.
- Aspose.Pdf uses 1‑based indexing for pages; ensure the correct page number is supplied.
- The Rotation enum values (e.g., on180) are case‑sensitive and must match the enum definition.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for stamps patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-07 | Run: `20261207_185056_d0019c`
<!-- AUTOGENERATED:END -->
