---
name: headers-and-footers
description: C# examples for headers-and-footers using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - headers-and-footers

> **Headers and footers** in PDF using C# / .NET -- **43** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **headers-and-footers** category.
This folder contains standalone C# examples for headers-and-footers operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **headers-and-footers**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (43/43 files) ← category-specific
- `using Aspose.Pdf.Text;` (28/43 files) ← category-specific
- `using Aspose.Pdf.Facades;` (9/43 files)
- `using Aspose.Pdf.Annotations;` (3/43 files)
- `using Aspose.Pdf.Drawing;` (3/43 files)
- `using System;` (43/43 files)
- `using System.IO;` (43/43 files)
- `using System.Collections.Generic;` (2/43 files)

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
| [add-bold-page-numbers-to-pdf](./add-bold-page-numbers-to-pdf.cs) | Add Bold Page Numbers to PDF | `Document`, `PageNumberStamp`, `TextState` | Demonstrates loading a PDF, creating a PageNumberStamp with bold font style, applying it to every... |
| [add-bold-page-numbers-to-pdf__v2](./add-bold-page-numbers-to-pdf__v2.cs) | Add Bold Page Numbers to PDF | `Document`, `Page`, `TextFragment` | Shows how to load a PDF with Aspose.Pdf, iterate through each page, add a bold page number as a T... |
| [add-centered-page-numbers-to-pdf](./add-centered-page-numbers-to-pdf.cs) | Add Centered Page Numbers to PDF | `Document`, `PageNumberStamp`, `AddStamp` | Demonstrates loading a PDF, creating a PageNumberStamp with centered horizontal alignment, applyi... |
| [add-centered-page-numbers-to-pdf__v2](./add-centered-page-numbers-to-pdf__v2.cs) | Add Centered Page Numbers to PDF | `Document`, `PageNumberStamp`, `AddStamp` | Demonstrates loading a PDF, creating a PageNumberStamp with a bottom margin of 5 points and cente... |
| [add-combined-text-image-header-to-pdf](./add-combined-text-image-header-to-pdf.cs) | Add Combined Text and Image Header to PDF | `Document`, `HeaderFooter`, `Table` | Demonstrates how to create a header that contains both text and an image using a table, apply it ... |
| [add-footer-and-page-numbers-to-pdf](./add-footer-and-page-numbers-to-pdf.cs) | Add Footer and Page Numbers to PDF | `Document`, `Page`, `TextFragment` | Loads an existing PDF, adds a centered footer text and a right‑aligned page number on each page w... |
| [add-footer-text-to-pdf-pages](./add-footer-text-to-pdf-pages.cs) | Add Footer Text to Each PDF Page | `Document`, `Page`, `TextFragment` | Shows how to load a PDF with Aspose.Pdf, iterate through its pages, add a text fragment as a foot... |
| [add-footer-with-text-and-image](./add-footer-with-text-and-image.cs) | Add Footer with Text and Image to PDF | `Document`, `HeaderFooter`, `Table` | Demonstrates loading a PDF, creating a footer that combines left‑aligned text and a right‑aligned... |
| [add-header-and-custom-page-numbers](./add-header-and-custom-page-numbers.cs) | Add Header and Custom Page Numbers to PDF | `Document`, `Page`, `TextFragment` | Loads an existing PDF, inserts a styled header on each page, and adds a custom formatted page‑num... |
| [add-header-and-footer-to-pdf__v2](./add-header-and-footer-to-pdf__v2.cs) | Add Header and Footer to PDF Pages | `Document`, `HeaderFooter`, `TextFragment` | Demonstrates loading a PDF, creating a custom text header and footer, applying them to every page... |
| [add-header-and-footer-to-pdf__v3](./add-header-and-footer-to-pdf__v3.cs) | Add Header and Footer to PDF | `Document`, `Page`, `HeaderFooter` | Demonstrates loading a PDF with Aspose.Pdf, adding an HTML‑based header and a text footer to each... |
| [add-header-and-page-numbers-to-pdf](./add-header-and-page-numbers-to-pdf.cs) | Add Header and Page Numbers to PDF | `Document`, `Page`, `TextStamp` | Shows how to load a PDF, add a centered text header and a page number stamp with a specific font ... |
| [add-header-image-footer-text-to-pdf](./add-header-image-footer-text-to-pdf.cs) | Add Header Image and Footer Text to PDF Pages | `Document`, `ImageStamp`, `TextFragment` | Demonstrates loading a PDF, inserting a centered header image and a centered footer text on each ... |
| [add-header-image-to-pdf-pages__v2](./add-header-image-to-pdf-pages__v2.cs) | Add Header Image to All PDF Pages | `Document`, `ImageStamp`, `AddStamp` | Shows how to load a PDF with Aspose.Pdf, create an ImageStamp from a local image, and apply it as... |
| [add-header-text-image-page-numbers](./add-header-text-image-page-numbers.cs) | Add Header with Text and Image and Page Numbers to PDF | `Document`, `Page`, `TextFragment` | Demonstrates loading a PDF, inserting a header that contains both text and an image, adding autom... |
| [add-header-text-to-all-pdf-pages](./add-header-text-to-all-pdf-pages.cs) | Add Header Text to All PDF Pages | `Document`, `Page`, `TextFragment` | Shows how to load a PDF with Aspose.Pdf, add a text header fragment to each page, and save the mo... |
| [add-html-footer-and-centered-page-numbers](./add-html-footer-and-centered-page-numbers.cs) | Add HTML Footer and Centered Page Numbers to PDF | `Document`, `HeaderFooter`, `HtmlFragment` | Loads a PDF, adds an HTML footer to each page and a centered page number stamp, then saves the mo... |
| [add-html-footer-with-document-title-to-pdf-pages](./add-html-footer-with-document-title-to-pdf-pages.cs) | Add HTML Footer with Document Title to PDF Pages | `Document`, `HeaderFooter`, `HtmlFragment` | Demonstrates loading a PDF, extracting its title (or filename), creating an HTML footer fragment,... |
| [add-html-header-and-starting-page-number](./add-html-header-and-starting-page-number.cs) | Add HTML Header and Custom Starting Page Numbers to PDF | `Document`, `Page`, `HeaderFooter` | The example loads an existing PDF, adds an HTML‑based header to every page, inserts a page‑number... |
| [add-html-header-footer-to-pdf](./add-html-header-footer-to-pdf.cs) | Add HTML Header and Footer to PDF | `Document`, `Page`, `HeaderFooter` | Demonstrates loading a PDF, creating header and footer using HTML fragments, applying them to eve... |
| [add-html-header-image-footer-to-pdf](./add-html-header-image-footer-to-pdf.cs) | Add HTML Header and Image Footer to PDF | `Document`, `Page`, `HtmlFragment` | Demonstrates loading a PDF, inserting an HTML header on each page and adding an image stamp as a ... |
| [add-html-header-to-pdf-pages](./add-html-header-to-pdf-pages.cs) | Add HTML Header to Each PDF Page | `Document`, `Page`, `HtmlFragment` | Loads a PDF, creates an HTML fragment with custom styling, inserts it as a header on every page, ... |
| [add-html-header-to-pdf-pages__v2](./add-html-header-to-pdf-pages__v2.cs) | Add HTML Header to All PDF Pages | `Document`, `HtmlFragment`, `Page` | Demonstrates loading an existing PDF, creating an HtmlFragment with a styled paragraph, inserting... |
| [add-image-footer-and-right-page-numbers](./add-image-footer-and-right-page-numbers.cs) | Add Image Footer and Right-Aligned Page Numbers to PDF | `Document`, `Page`, `ImageStamp` | The example loads an existing PDF, adds a centered image as a footer on each page, inserts a righ... |
| [add-image-footer-to-pdf-pages__v2](./add-image-footer-to-pdf-pages__v2.cs) | Add Image Footer to PDF Pages | `Document`, `ImageStamp`, `AddStamp` | Shows how to load a PDF with Aspose.Pdf, create an ImageStamp from a PNG, position it as a bottom... |
| [add-image-footer-to-pdf-pages__v3](./add-image-footer-to-pdf-pages__v3.cs) | Add Image Footer to PDF Pages | `Document`, `ImageStamp`, `Page` | Shows how to load a PDF, create an ImageStamp from a JPEG, place it centered at the bottom of eac... |
| [add-image-header-and-page-numbers](./add-image-header-and-page-numbers.cs) | Add Image Header and Custom Page Numbers to PDF | `Document`, `ImageStamp`, `TextStamp` | Demonstrates loading a PDF, inserting an image as a header on each page, adding page numbers that... |
| [add-image-header-remove-bates-numbering](./add-image-header-remove-bates-numbering.cs) | Add Image Header and Remove Bates Numbering from PDF | `Document`, `Page`, `ImageStamp` | Loads a PDF, deletes all page artifacts (including Bates numbering), adds a centered image header... |
| [add-page-number-footer-confidential](./add-page-number-footer-confidential.cs) | Add Page Number Footer with Confidential Text to PDF | `Document`, `PageNumberStamp`, `AddStamp` | Demonstrates loading a PDF, creating a PageNumberStamp as a footer with a custom format, applying... |
| [add-page-numbers-starting-at-5](./add-page-numbers-starting-at-5.cs) | Add Page Numbers Starting at 5 to PDF | `Document`, `Page`, `PageNumberStamp` | Demonstrates how to load a PDF, create a PageNumberStamp with a custom starting number, apply it ... |
| ... | | | *and 13 more files* |

## Category Statistics
- Total examples: 43

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for headers-and-footers patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-03 | Run: `20261203_135457_d37804`
<!-- AUTOGENERATED:END -->
