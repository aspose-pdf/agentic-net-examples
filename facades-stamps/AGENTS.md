---
name: facades-stamps
description: C# examples for facades-stamps using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-stamps

> **Facades stamps** in PDF using C# / .NET -- **239** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-stamps** category.
This folder contains standalone C# examples for facades-stamps operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-stamps**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (181/239 files) ← category-specific
- `using Aspose.Pdf;` (143/239 files) ← category-specific
- `using Aspose.Pdf.Text;` (44/239 files)
- `using Aspose.Pdf.Drawing;` (19/239 files)
- `using Aspose.Pdf.Forms;` (3/239 files)
- `using Aspose.Pdf.Annotations;` (1/239 files)
- `using System;` (239/239 files)
- `using System.IO;` (236/239 files)
- `using System.Drawing;` (30/239 files)
- `using System.Drawing.Imaging;` (15/239 files)
- `using System.Linq;` (6/239 files)
- `using System.Text;` (1/239 files)

## Common Code Pattern

Most files in this category use `PdfFileStamp` from `Aspose.Pdf.Facades`:

```csharp
PdfFileStamp tool = new PdfFileStamp();
tool.BindPdf("input.pdf");
// ... PdfFileStamp operations ...
tool.Save("output.pdf");
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [add-background-text-stamp-to-pdf](./add-background-text-stamp-to-pdf.cs) | Add Background Text Stamp to All PDF Pages | `PdfFileStamp`, `Stamp`, `TextState` | Loads a PDF, creates a red Arial text stamp as a background, applies it to every page, and saves ... |
| [add-background-watermark-to-specific-pdf-pages](./add-background-watermark-to-specific-pdf-pages.cs) | Add Background Text Watermark to Selected PDF Pages | `TextStamp`, `Document`, `AddStamp` | Demonstrates how to create a semi‑transparent background text stamp and apply it to pages 2 throu... |
| [add-bmp-image-stamp-to-pdf-page](./add-bmp-image-stamp-to-pdf-page.cs) | Add BMP Image Stamp to a Specific PDF Page | `Document`, `ImageStamp`, `Width` | Demonstrates loading a PDF with Aspose.Pdf, creating an ImageStamp from a BMP file, positioning i... |
| [add-bmp-image-stamp-to-specific-pdf-page](./add-bmp-image-stamp-to-specific-pdf-page.cs) | Add BMP Image Stamp to Specific PDF Page | `Stamp`, `PdfFileStamp`, `BindImage` | Demonstrates loading a PDF with PdfFileStamp, binding a BMP image as a stamp, setting its size, a... |
| [add-bmp-image-stamp-to-specific-pdf-page__v2](./add-bmp-image-stamp-to-specific-pdf-page__v2.cs) | Add BMP Image Stamp to Specific PDF Page | `Document`, `ImageStamp`, `HorizontalAlignment` | Demonstrates loading a PDF, creating an ImageStamp from a BMP file, positioning it at (200,200) w... |
| [add-confidential-text-and-logo-stamp](./add-confidential-text-and-logo-stamp.cs) | Add Image and Text Stamps to PDF Pages | `Document`, `ImageStamp`, `TextStamp` | Demonstrates how to place a company logo image and a bold 'Confidential' text stamp on every page... |
| [add-creation-date-stamp](./add-creation-date-stamp.cs) | Add Creation Date Stamp to PDF Pages | `Document`, `Page`, `TextStamp` | Shows how to read a PDF's creation date and add it as a text stamp in the top‑left corner of each... |
| [add-custom-border-stamp-to-pdf](./add-custom-border-stamp-to-pdf.cs) | Apply Custom Border Stamp to PDF Pages | `Document`, `Page`, `TextAnnotation` | Shows how to add a text annotation with a colored, thick border to each page of a PDF to highligh... |
| [add-custom-sized-stamp-to-pdf-page](./add-custom-sized-stamp-to-pdf-page.cs) | Add Custom-Sized Stamp to PDF Page | `PdfFileStamp`, `BindPdf`, `AddStamp` | Shows how to use Aspose.Pdf.Facades PdfFileStamp to bind a PDF, create a stamp from a source page... |
| [add-dynamic-text-stamp-to-pdf](./add-dynamic-text-stamp-to-pdf.cs) | Add Dynamic Text Stamp to PDF Pages | `Document`, `TextStamp`, `AddStamp` | Demonstrates creating a TextStamp with dynamic content using string interpolation and applying it... |
| [add-file-name-header-stamp-to-pdf](./add-file-name-header-stamp-to-pdf.cs) | Add File Name Header Stamp to PDF | `Document`, `TextStamp`, `FontRepository` | Demonstrates how to create a text stamp that shows the source PDF's file name and add it as a cen... |
| [add-footer-date-stamp-to-last-pdf-page](./add-footer-date-stamp-to-last-pdf-page.cs) | Add Footer Date Stamp to Last PDF Page | `Document`, `TextStamp`, `TextState` | Shows how to insert a footer stamp with the current date (MM-dd-yyyy) on the last page of a PDF u... |
| [add-footer-stamp-10-points-above-bottom](./add-footer-stamp-10-points-above-bottom.cs) | Add Footer Image Stamp 10 Points Above Bottom | `Document`, `ImageStamp`, `AddStamp` | Demonstrates how to place an image stamp as a footer exactly 10 points above the bottom edge of e... |
| [add-footer-with-page-count](./add-footer-with-page-count.cs) | Add Footer Stamp with Page Count to PDF | `Document`, `Page`, `TextStamp` | Shows how to add a footer text stamp that automatically displays the current page number and tota... |
| [add-header-barcode-stamp](./add-header-barcode-stamp.cs) | Add Header Barcode Stamp to PDF Pages | `Document`, `Rectangle`, `TextBoxField` | Shows how to create a header stamp that inserts a dynamically generated barcode image on each pag... |
| [add-header-stamp-to-pdf-pages](./add-header-stamp-to-pdf-pages.cs) | Add Header Stamp to All PDF Pages | `Document`, `Page`, `TextStamp` | Shows how to load a PDF with Aspose.Pdf, create a TextStamp as a header, and apply it to every pa... |
| [add-image-and-text-stamps-with-layers](./add-image-and-text-stamps-with-layers.cs) | Add Image and Text Stamps with Background/Foreground Layers | `PdfFileStamp`, `BindPdf`, `AddStamp` | Demonstrates loading a PDF, applying a foreground image stamp and a background rotated text stamp... |
| [add-image-stamp-and-page-numbers](./add-image-stamp-and-page-numbers.cs) | Add Image Stamp and Page Numbers to PDF | `PdfFileStamp`, `Stamp`, `Document` | Demonstrates how to bind a PDF with PdfFileStamp, apply an image stamp to every page, add default... |
| [add-image-stamp-quality-100](./add-image-stamp-quality-100.cs) | Add Image Stamp with Quality 100 to PDF Pages | `Document`, `ImageStamp`, `AddStamp` | Demonstrates loading a PDF, creating an ImageStamp with maximum quality, applying it to every pag... |
| [add-image-stamp-quality-80-to-pdf](./add-image-stamp-quality-80-to-pdf.cs) | Add Image Stamp with Quality 80 to PDF | `PdfFileStamp`, `Stamp`, `BindPdf` | Demonstrates loading a PDF with PdfFileStamp, re‑encoding an image to JPEG at quality 80, applyin... |
| [add-image-stamp-to-all-pdf-pages](./add-image-stamp-to-all-pdf-pages.cs) | Add Image Stamp to All PDF Pages | `ImageStamp`, `Document`, `Page` | Shows how to load a PDF, create an ImageStamp, apply it to every page, and save the resulting sta... |
| [add-image-stamp-to-even-pages](./add-image-stamp-to-even-pages.cs) | Add Image Stamp to Even Pages of a PDF | `Document`, `PdfFileStamp`, `Stamp` | Demonstrates using Aspose.Pdf.Facades to place an image stamp on all even-numbered pages of a PDF... |
| [add-image-stamp-to-middle-page](./add-image-stamp-to-middle-page.cs) | Add Image Stamp to Middle Page of PDF | `PdfFileInfo`, `NumberOfPages`, `PdfFileStamp` | Shows how to load a PDF, determine its middle page, apply a 180° rotated image stamp to that page... |
| [add-image-stamp-to-page-18-at-90-percent](./add-image-stamp-to-page-18-at-90-percent.cs) | Add Image Stamp to Page 18 at 90% Position | `Document`, `Rectangle`, `Stamp` | Demonstrates using Aspose.Pdf.Facades.PdfFileStamp to place an image stamp on page 18 of a PDF, p... |
| [add-image-stamp-to-pdf-page-25](./add-image-stamp-to-pdf-page-25.cs) | Add Image Stamp to PDF Page 25 | `Stamp`, `PdfFileStamp`, `BindImage` | Loads a PDF, creates an image stamp with no rotation, applies it only to page 25, and saves the s... |
| [add-image-stamp-to-pdf-page-center](./add-image-stamp-to-pdf-page-center.cs) | Add Image Stamp to PDF Page Center | `Document`, `Stamp`, `BindImage` | Demonstrates how to load a PDF with PdfFileStamp, bind a PNG image as a stamp, position it at the... |
| [add-image-stamp-to-pdf-pages](./add-image-stamp-to-pdf-pages.cs) | Add Image Stamp to PDF Pages | `Document`, `ImageStamp`, `HorizontalAlignment` | The example loads a PDF document, creates an ImageStamp with alignment and opacity settings, appl... |
| [add-image-stamp-to-pdf-pages__v2](./add-image-stamp-to-pdf-pages__v2.cs) | Add Image Stamp to Specific PDF Pages | `PdfFileStamp`, `Stamp`, `BindImage` | Demonstrates loading a PDF with PdfFileStamp, configuring an image stamp, applying it to pages 2‑... |
| [add-image-stamp-to-pdf](./add-image-stamp-to-pdf.cs) | Add Image Stamp to PDF with Background | `PdfFileStamp`, `Stamp`, `BindPdf` | Shows how to load a PDF, apply an image stamp at a specific origin with compression quality and b... |
| [add-image-stamp-to-pdfs-preserve-filenames](./add-image-stamp-to-pdfs-preserve-filenames.cs) | Add Image Stamp to PDFs and Save to Output Folder | `Document`, `ImageStamp`, `AddStamp` | The example loads each PDF from a source folder, applies an image stamp to every page, and saves ... |
| ... | | | *and 209 more files* |

## Category Statistics
- Total examples: 239

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Facades.EncodingType`
- `Aspose.Pdf.Facades.FontStyle`
- `Aspose.Pdf.Facades.FormattedText`
- `Aspose.Pdf.Facades.PdfContentEditor`
- `Aspose.Pdf.Facades.PdfFileStamp`
- `Aspose.Pdf.Facades.PdfFileStamp.AddHeader(System.IO.Stream, int)`
- `Aspose.Pdf.Facades.PdfFileStamp.BindPdf(string)`
- `Aspose.Pdf.Facades.PdfFileStamp.Close()`
- `Aspose.Pdf.Facades.PdfFileStamp.Save(string)`
- `Aspose.Pdf.Facades.Stamp`
- `Aspose.Pdf.Facades.StampInfo`
- `System.Drawing.Color`
- `System.Drawing.Image`

### Rules
- Create a PdfFileStamp instance, bind it to {input_pdf} with BindPdf, then call AddFooter({image_stream}, {int}) to place the image footer on each page, finally Save({output_pdf}) and Close() the stamp object.
- The image for the footer must be provided as a readable Stream (e.g., FileStream opened with FileMode.Open); the integer argument specifies the vertical offset (in points) from the bottom edge of the page.
- Instantiate a PdfFileStamp object, then call BindPdf({input_pdf}) to load the source document.
- Call AddHeader({image_stream}, {int}) on the bound PdfFileStamp to place an image header on each page, where the integer specifies the vertical offset from the top.
- Save the modified document with Save({output_pdf}) and release resources with Close().

### Warnings
- PdfFileStamp belongs to the Aspose.Pdf.Facades namespace, which may be deprecated in newer releases; consider using the Document class with Stamp objects for future compatibility.
- The example does not explicitly dispose the FileStream; callers should ensure proper disposal of streams to avoid resource leaks.
- The example uses a raw FileStream without a using statement; callers should ensure the stream is disposed.
- AddHeader expects the image stream to be positioned at the beginning; callers must reset the stream if reused.
- Method signatures (e.g., SetOrigin) may accept double rather than float; adjust types accordingly.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-stamps patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-01 | Run: `20261201_224506_232e7d`
<!-- AUTOGENERATED:END -->
