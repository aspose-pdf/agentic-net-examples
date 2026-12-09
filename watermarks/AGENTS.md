---
name: watermarks
description: C# examples for watermarks using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - watermarks

> **Watermarks** in PDF using C# / .NET -- **23** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **watermarks** category.
This folder contains standalone C# examples for watermarks operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **watermarks**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (23/23 files) ← category-specific
- `using Aspose.Pdf.Text;` (15/23 files) ← category-specific
- `using Aspose.Pdf.Annotations;` (9/23 files)
- `using Aspose.Pdf.Drawing;` (2/23 files)
- `using Aspose.Pdf.Facades;` (1/23 files)
- `using System;` (23/23 files)
- `using System.IO;` (23/23 files)
- `using System.Collections.Generic;` (2/23 files)
- `using System.Text.Json;` (2/23 files)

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
| [add-centered-text-watermark-to-pdf](./add-centered-text-watermark-to-pdf.cs) | Add Centered Text Watermark to All PDF Pages | `Document`, `AddStamp`, `TextStamp` | Shows how to load a PDF with Aspose.Pdf, create a centered semi‑transparent text stamp, apply it ... |
| [add-confidential-watermark-to-pdf](./add-confidential-watermark-to-pdf.cs) | Add Confidential Text Watermark to PDF Pages | `Document`, `Page`, `WatermarkArtifact` | The example loads an existing PDF, adds a semi‑transparent red "CONFIDENTIAL" watermark to every ... |
| [add-draft-watermark-to-pdf-pages](./add-draft-watermark-to-pdf-pages.cs) | Add Draft Watermark to All PDF Pages | `Document`, `WatermarkArtifact`, `Pages` | Loads a PDF, adds a semi‑transparent "DRAFT" watermark to each page using WatermarkArtifact, and ... |
| [add-foreground-watermark-last-page](./add-foreground-watermark-last-page.cs) | Add Foreground Watermark to Last PDF Page | `Document`, `Page`, `WatermarkArtifact` | Shows how to load a PDF, create a WatermarkArtifact with styled text, add it as a foreground arti... |
| [add-large-blue-watermark-to-pdf-pages](./add-large-blue-watermark-to-pdf-pages.cs) | Add Large Blue Watermark to PDF Pages | `Document`, `Page`, `WatermarkArtifact` | Demonstrates loading a PDF, creating a WatermarkArtifact with a 72‑point blue font, adding it to ... |
| [add-large-text-watermark-to-pdf-pages](./add-large-text-watermark-to-pdf-pages.cs) | Add Large Text Watermark to PDF Pages | `Document`, `WatermarkArtifact`, `TextState` | Shows how to load a PDF, create a WatermarkArtifact with 72‑point Arial text, apply it to every p... |
| [add-logo-and-formatted-text-to-first-page](./add-logo-and-formatted-text-to-first-page.cs) | Add Logo and Formatted Text to First PDF Page | `Document`, `ImageStamp`, `TextFragment` | The example loads an existing PDF, places a logo image on the first page, and adds three lines of... |
| [add-rotated-background-watermark-to-pdf](./add-rotated-background-watermark-to-pdf.cs) | Add Rotated Background Watermark to PDF Pages | `Document`, `Page`, `WatermarkArtifact` | Shows how to load a PDF, add a 45-degree semi‑transparent background watermark artifact to each p... |
| [add-rotated-watermark-artifacts](./add-rotated-watermark-artifacts.cs) | Add Rotated Watermark Artifacts to a PDF Page | `Document`, `Page`, `WatermarkArtifact` | Demonstrates loading a PDF, creating a WatermarkArtifact, duplicating it with a different rotatio... |
| [add-text-watermark-to-pdf-pages](./add-text-watermark-to-pdf-pages.cs) | Add Text Watermark to PDF Pages | `Document`, `WatermarkArtifact`, `TextState` | Demonstrates loading a PDF, creating a WatermarkArtifact with a Courier font, applying it to each... |
| [add-watermark-artifact-and-count](./add-watermark-artifact-and-count.cs) | Add Watermark Artifact and Count PDF Artifacts | `Document`, `Page`, `WatermarkArtifact` | The example loads a PDF, adds a WatermarkArtifact to each page, enumerates all page artifacts to ... |
| [add-watermark-artifact-right-bottom](./add-watermark-artifact-right-bottom.cs) | Add Right‑Bottom Watermark Artifact to PDF | `Document`, `Page`, `WatermarkArtifact` | Loads a PDF, creates a WatermarkArtifact with right‑horizontal and bottom‑vertical alignment, add... |
| [add-watermark-artifact-rotate-pdf](./add-watermark-artifact-rotate-pdf.cs) | Add Watermark Artifact and Rotate It in PDF | `Document`, `Page`, `WatermarkArtifact` | Demonstrates loading a PDF, adding a WatermarkArtifact to the first page, setting its rotation to... |
| [add-watermark-artifact-set-opacity](./add-watermark-artifact-set-opacity.cs) | Add Watermark Artifact and Set Opacity | `Document`, `WatermarkArtifact`, `Point` | Demonstrates loading a PDF, adding a WatermarkArtifact with text and alignment, changing its opac... |
| [add-watermark-artifact-to-page-three](./add-watermark-artifact-to-page-three.cs) | Add Watermark Artifact to Page 3 of a PDF | `Document`, `Page`, `WatermarkArtifact` | Demonstrates loading a PDF, creating a default WatermarkArtifact, adding it to the third page, an... |
| [add-watermark-toggle-background-flag](./add-watermark-toggle-background-flag.cs) | Add WatermarkArtifact and Toggle Background Flag | `Document`, `Page`, `WatermarkArtifact` | Demonstrates loading a PDF, adding a WatermarkArtifact to each page, toggling its IsBackground pr... |
| [add-watermarkartifact-report](./add-watermarkartifact-report.cs) | Add WatermarkArtifact to PDF Pages and Report Properties | `Document`, `Page`, `WatermarkArtifact` | Loads a PDF, adds a WatermarkArtifact to each page, saves the modified document, and then iterate... |
| [add-watermarkartifact-to-multiple-pages](./add-watermarkartifact-to-multiple-pages.cs) | Add WatermarkArtifact to Multiple PDF Pages | `Document`, `WatermarkArtifact`, `TextState` | Loads a PDF, creates a WatermarkArtifact with text, adds it to the first page, copies its propert... |
| [clone-pdf-with-watermark](./clone-pdf-with-watermark.cs) | Clone PDF and Preserve Watermark Artifacts | `Document`, `Page`, `WatermarkArtifact` | Loads a PDF, adds a WatermarkArtifact to each page, clones the document by copying pages (preserv... |
| [extract-watermark-coordinates-to-csv](./extract-watermark-coordinates-to-csv.cs) | Extract Watermark Coordinates from PDF to CSV | `Document`, `Page`, `Annotation` | Loads a PDF, iterates through each page's annotations, extracts the bounding rectangle of any Wat... |
| [extract-watermark-metadata-from-pdf](./extract-watermark-metadata-from-pdf.cs) | Extract Watermark Metadata from PDF Pages | `Document`, `Page`, `Artifact` | Demonstrates loading a PDF with Aspose.Pdf, iterating each page's artifacts, extracting Watermark... |
| [list-distinct-watermark-artifact-subtypes](./list-distinct-watermark-artifact-subtypes.cs) | List Distinct Watermark Artifact Subtypes in a PDF | `Document`, `Page`, `Artifact` | Loads a PDF, scans each page for artifacts of subtype "Watermark", collects the distinct watermar... |
| [load-a-pdf-add-a-centered-blue-courier-watermark-u...](./load-a-pdf-add-a-centered-blue-courier-watermark-using-watermarkartifact-then-save-the-pdf.cs) | Load A Pdf Add A Centered Blue Courier Watermark Using Water... |  | Load A Pdf Add A Centered Blue Courier Watermark Using Watermarkartifact Then Save The Pdf |

## Category Statistics
- Total examples: 23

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
- Review code examples in this folder for watermarks patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Run: `20261209_082840_fdb09a`
<!-- AUTOGENERATED:END -->
