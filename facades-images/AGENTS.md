---
name: facades-images
description: C# examples for facades-images using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-images

> **Facades images** in PDF using C# / .NET -- **36** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-images** category.
This folder contains standalone C# examples for facades-images operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-images**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (35/36 files) ← category-specific
- `using Aspose.Pdf;` (15/36 files)
- `using Aspose.Pdf.Devices;` (5/36 files)
- `using Aspose.Pdf.Drawing;` (2/36 files)
- `using Aspose.Pdf.Text;` (2/36 files)
- `using System;` (36/36 files)
- `using System.IO;` (36/36 files)
- `using System.Drawing.Imaging;` (5/36 files)
- `using System.Drawing;` (1/36 files)
- `using System.Text;` (1/36 files)

## Common Code Pattern

Most files in this category use `PdfFileMend` from `Aspose.Pdf.Facades`:

```csharp
PdfFileMend tool = new PdfFileMend();
tool.BindPdf("input.pdf");
// ... PdfFileMend operations ...
tool.Save("output.pdf");
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [add-and-replace-image-in-pdf](./add-and-replace-image-in-pdf.cs) | Add and Replace Image in PDF using PdfFileMend and PdfConten... | `PdfFileMend`, `BindPdf`, `AddImage` | Shows how to bind a PDF, insert an image at specific page coordinates with PdfFileMend, then repl... |
| [add-bmp-image-to-pdf-page](./add-bmp-image-to-pdf-page.cs) | Add BMP Image to Specific PDF Page using PdfFileMend | `PdfFileMend`, `Document`, `BindPdf` | Demonstrates binding a PDF with PdfFileMend, inserting a BMP image onto page 16 at coordinates (5... |
| [add-gif-image-to-pdf-page](./add-gif-image-to-pdf-page.cs) | Add GIF Image to Specific PDF Page using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Demonstrates binding an existing PDF with PdfFileMend, inserting a GIF image onto page 17 at give... |
| [add-gif-image-to-pdf-page__v2](./add-gif-image-to-pdf-page__v2.cs) | Add GIF Image to Specific PDF Page Using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Demonstrates how to bind an existing PDF, insert a GIF image from a stream onto page 44 at given ... |
| [add-image-and-caption-to-pdf-page](./add-image-and-caption-to-pdf-page.cs) | Add Image and Caption to Specific PDF Page | `PdfFileMend`, `BindPdf`, `AddImage` | Shows how to bind an existing PDF with PdfFileMend, insert an image on page 11 at (250,250), add ... |
| [add-image-and-text-overlay-to-pdf-page](./add-image-and-text-overlay-to-pdf-page.cs) | Add Image and Formatted Text Overlay to Specific PDF Page | `PdfFileMend`, `BindPdf`, `AddImage` | Shows how to bind an existing PDF with PdfFileMend, place an image on page 33 at (250,250), overl... |
| [add-image-to-pdf-page-using-pdffilemend](./add-image-to-pdf-page-using-pdffilemend.cs) | Add Image to Specific PDF Page | `PdfFileMend`, `BindPdf`, `AddImage` | Demonstrates loading a PDF, inserting an image onto page two at given coordinates using PdfFileMe... |
| [add-image-to-pdf-page-using-pdffilemend__v2](./add-image-to-pdf-page-using-pdffilemend__v2.cs) | Add Image to Specific PDF Page Preserving Aspect Ratio | `Document`, `PdfFileMend`, `BindPdf` | Shows how to load a PDF, compute an image's height to maintain its original aspect ratio, and ins... |
| [add-image-to-specific-page-using-pdffilemend](./add-image-to-specific-page-using-pdffilemend.cs) | Add Image to Specific PDF Page Using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Shows how to bind an existing PDF, insert an image into a rectangle on page 27, and save the upda... |
| [add-image-to-specific-pdf-page](./add-image-to-specific-pdf-page.cs) | Add Image to Specific PDF Page Using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Demonstrates how to bind an existing PDF with PdfFileMend, insert an image into a defined rectang... |
| [add-jpg-image-to-pdf-page](./add-jpg-image-to-pdf-page.cs) | Add JPG Image to Specific PDF Page using PdfFileMend | `PdfFileMend`, `Document`, `BindPdf` | Demonstrates how to bind an existing PDF with PdfFileMend, insert a JPG image onto page two at gi... |
| [add-jpg-image-to-pdf-page__v2](./add-jpg-image-to-pdf-page__v2.cs) | Add JPG Image to a Specific PDF Page with PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Demonstrates how to bind an existing PDF, insert a JPG image onto page 19 at given coordinates, a... |
| [add-jpg-image-to-pdf-page__v3](./add-jpg-image-to-pdf-page__v3.cs) | Add JPG Image to Specific PDF Page Using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Shows how to bind an existing PDF with PdfFileMend, insert a JPG image onto page 25 at given coor... |
| [add-multiple-images-to-pdf-pages](./add-multiple-images-to-pdf-pages.cs) | Add Multiple Images to Specific PDF Pages Using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Shows how to bind an existing PDF, insert several images at defined coordinates on different page... |
| [add-png-image-to-first-page-pdf](./add-png-image-to-first-page-pdf.cs) | Add PNG Image to First Page of PDF using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Demonstrates binding an existing PDF, inserting a PNG image from a stream onto page 1 within a de... |
| [add-png-image-to-pdf-page__v2](./add-png-image-to-pdf-page__v2.cs) | Add PNG Image to a Specific PDF Page with PdfFileMend | `PdfFileMend`, `Document`, `BindPdf` | Demonstrates how to bind an existing PDF using PdfFileMend, insert a PNG image onto page 18 at co... |
| [add-png-image-to-specific-pdf-page](./add-png-image-to-specific-pdf-page.cs) | Add PNG Image to Specific PDF Page Using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Shows how to bind an existing PDF with PdfFileMend, insert a PNG image from a memory stream onto ... |
| [add-scaled-image-to-pdf-page](./add-scaled-image-to-pdf-page.cs) | Add Image to Specific PDF Page Using PdfFileMend | `Document`, `PdfFileMend`, `BindPdf` | Loads a PDF, binds it to PdfFileMend, adds an image to page 4 with scaled width and height, and s... |
| [bind-pdf-convert-first-page-to-png](./bind-pdf-convert-first-page-to-png.cs) | Bind PDF and Export First Page as PNG | `BindPdf`, `Save`, `BindPdf` | Demonstrates how to bind a PDF using PdfFileMend, then convert its first page to a PNG image with... |
| [convert-pdf-page-41-to-bmp](./convert-pdf-page-41-to-bmp.cs) | Bind PDF and Convert Page 41 to BMP | `PdfFileMend`, `Document`, `Substitutions` | Shows how to bind a PDF with PdfFileMend, optionally substitute fonts, and render a specific page... |
| [convert-pdf-pages-to-png__v12](./convert-pdf-pages-to-png__v12.cs) | Convert Specific PDF Pages to PNG Using PdfFileMend and PdfC... | `PdfFileMend`, `PdfConverter`, `BindPdf` | Shows how to bind a PDF with PdfFileMend and then convert pages 42 and 43 into separate PNG image... |
| [convert-pdf-to-multi-page-tiff__v7](./convert-pdf-to-multi-page-tiff__v7.cs) | Convert PDF to Multi‑Page TIFF using PdfFileMend | `BindPdf`, `Document`, `BindPdf` | Shows how to bind a PDF with PdfFileMend and then convert the entire document into a multi‑page T... |
| [extract-image-add-to-pdf-page](./extract-image-add-to-pdf-page.cs) | Extract an Image and Insert It on a Specific PDF Page | `PdfExtractor`, `BindPdf`, `ExtractImage` | Demonstrates how to use Aspose.Pdf.Facades to extract the first image from a PDF and then add tha... |
| [extract-images-from-pdf__v16](./extract-images-from-pdf__v16.cs) | Extract Images from PDF using PdfExtractor | `PdfExtractor`, `BindPdf`, `ExtractImage` | Shows how to bind a PDF with Aspose.Pdf.Facades.PdfExtractor, iterate through all embedded images... |
| [extract-images-pdf-csv-manifest__v2](./extract-images-pdf-csv-manifest__v2.cs) | Extract Images from PDF and Create CSV Manifest | `Document`, `Page`, `Resources` | Shows how to load a PDF with Aspose.Pdf, extract each page's images to PNG files, and generate a ... |
| [insert-image-into-pdf-using-pdffilemend](./insert-image-into-pdf-using-pdffilemend.cs) | Insert Image into PDF using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Shows how to bind an existing PDF, add an image to a specific page, and save the modified documen... |
| [insert-image-into-pdf-using-pdffilemend__v2](./insert-image-into-pdf-using-pdffilemend__v2.cs) | Insert Image into PDF using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Demonstrates loading a PDF, inserting an image at specific coordinates with PdfFileMend, and savi... |
| [insert-multiple-images-into-pdf](./insert-multiple-images-into-pdf.cs) | Insert Multiple Images into PDF using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddImage` | Shows how to bind an existing PDF, add several images to specific pages with coordinates, and sav... |
| [overlay-gif-on-png-background-pdf](./overlay-gif-on-png-background-pdf.cs) | Overlay GIF on PNG Using PdfFileMend (Page 3) | `Document`, `Page`, `PdfFileMend` | Demonstrates how to bind a PDF with PdfFileMend, add a full‑page PNG as a background, and overlay... |
| [overlay-png-on-pdf-page](./overlay-png-on-pdf-page.cs) | Overlay PNG on PDF Page Using CompositingParameters | `PdfFileMend`, `BindPdf`, `AddImage` | Shows how to bind an existing PDF with PdfFileMend, overlay a PNG image onto a specific page usin... |
| ... | | | *and 6 more files* |

## Category Statistics
- Total examples: 36

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.CgmImportOptions`
- `Aspose.Pdf.Facades.ExtractImageMode`
- `Aspose.Pdf.Facades.ImportFormat`
- `Aspose.Pdf.Facades.PdfContentEditor`
- `Aspose.Pdf.Facades.PdfContentEditor.BindPdf(string)`
- `Aspose.Pdf.Facades.PdfContentEditor.DeleteImage()`
- `Aspose.Pdf.Facades.PdfContentEditor.DeleteImage(int, int[])`
- `Aspose.Pdf.Facades.PdfContentEditor.Save(string)`
- `Aspose.Pdf.Facades.PdfConverter`
- `Aspose.Pdf.Facades.PdfExtractor`
- `Aspose.Pdf.Facades.PdfFileMend`
- `Aspose.Pdf.Facades.PdfPageEditor`
- `Aspose.Pdf.Facades.PdfProducer`

### Rules
- Bind a PDF file to a PdfConverter with BindPdf({input_pdf}) before any conversion.
- Invoke DoConvert() on the PdfConverter to initialize the conversion process.
- Export the bound PDF to a TIFF image using SaveAsTIFF({output_tiff}) after DoConvert() has been called.
- Always release resources by calling Close() on the PdfConverter when finished.
- Bind the PDF document to a PdfExtractor instance using BindPdf({input_pdf}) before any extraction operation.

### Warnings
- PdfConverter belongs to the Aspose.Pdf.Facades namespace, which may be considered legacy in newer SDK versions; verify compatibility.
- The example uses System.Drawing.Imaging.ImageFormat for the output format, which may require additional NuGet packages (e.g., System.Drawing.Common) on non‑Windows platforms.
- GetNextImage overwrites files if the generated {output_image_path} collides; ensure unique filenames.
- GetNextImage writes the image data to the provided stream; the stream should be positioned appropriately before further use.
- The example writes images to files using DateTime.Now.Ticks for naming, which may cause naming collisions in rapid successive runs.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-images patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-31 | Run: `20261231_181553_c0dae8`
<!-- AUTOGENERATED:END -->
