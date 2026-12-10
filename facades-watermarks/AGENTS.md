---
name: facades-watermarks
description: C# examples for facades-watermarks using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-watermarks

> **Facades watermarks** in PDF using C# / .NET -- **6** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-watermarks** category.
This folder contains standalone C# examples for facades-watermarks operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-watermarks**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (5/6 files) ← category-specific
- `using Aspose.Pdf;` (3/6 files) ← category-specific
- `using Aspose.Pdf.Text;` (2/6 files)
- `using System;` (6/6 files)
- `using System.IO;` (6/6 files)
- `using System.Drawing;` (2/6 files)
- `using System.Linq;` (1/6 files)
- `using System.Text;` (1/6 files)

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
| [add-multi-line-diagonal-watermark](./add-multi-line-diagonal-watermark.cs) | Add Multi-Line Diagonal Watermark Using PdfFileStamp | `BindPdf`, `FormattedText`, `BindLogo` | Shows how to load a PDF with PdfFileStamp, create a multi-line formatted text stamp, set it as a ... |
| [add-multi-line-red-text-stamp-watermark](./add-multi-line-red-text-stamp-watermark.cs) | Add Multi-Line Red Text Stamp Watermark to PDF | `PdfFileStamp`, `FormattedText`, `Stamp` | Demonstrates loading a PDF with PdfFileStamp, creating a multi-line formatted text stamp in red, ... |
| [add-multi-line-text-stamp-watermark](./add-multi-line-text-stamp-watermark.cs) | Add Multi-Line Text Stamp Watermark to PDF | `PdfFileStamp`, `BindPdf`, `AddStamp` | Demonstrates loading a PDF with PdfFileStamp, creating a multi-line FormattedText stamp, adding e... |
| [add-multi-line-watermark-report](./add-multi-line-watermark-report.cs) | Add Multi‑Line Watermark to PDF and Generate Report | `Document`, `AddStamp`, `TextStamp` | Demonstrates loading a PDF with Aspose.Pdf, applying a multi‑line text stamp as a semi‑transparen... |
| [apply-multi-line-text-stamp-odd-pages](./apply-multi-line-text-stamp-odd-pages.cs) | Apply Multi‑Line Text Stamp to Odd Pages of a PDF | `Document`, `FormattedText`, `Stamp` | Demonstrates loading a PDF, creating a multi‑line formatted text stamp, and applying it only to o... |
| [apply-multi-line-watermark-even-pages](./apply-multi-line-watermark-even-pages.cs) | Apply Multi-Line Watermark to Even Pages Using PdfFileStamp | `Document`, `FormattedText`, `Stamp` | Demonstrates loading a PDF, creating a multi-line formatted text stamp, restricting it to even-nu... |

## Category Statistics
- Total examples: 6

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
- Review code examples in this folder for facades-watermarks patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-02 | Run: `20261202_051236_1d2e9b`
<!-- AUTOGENERATED:END -->
