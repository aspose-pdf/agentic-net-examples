---
name: facades-headers-and-footers
description: C# examples for facades-headers-and-footers using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-headers-and-footers

> **Facades headers and footers** in PDF using C# / .NET -- **34** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-headers-and-footers** category.
This folder contains standalone C# examples for facades-headers-and-footers operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-headers-and-footers**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (34/34 files) ← category-specific
- `using Aspose.Pdf.Text;` (12/34 files)
- `using Aspose.Pdf;` (10/34 files)
- `using System;` (34/34 files)
- `using System.IO;` (34/34 files)
- `using System.Drawing;` (14/34 files)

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
| [add-arabic-footer-to-pdf](./add-arabic-footer-to-pdf.cs) | Add Arabic Footer to PDF using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `FormattedText` | Shows how to load an existing PDF, create a FormattedText footer with Arabic text, add it with a ... |
| [add-blue-times-new-roman-footer](./add-blue-times-new-roman-footer.cs) | Add Blue Times New Roman Footer to PDF using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddFooter` | Demonstrates binding a PDF with PdfFileStamp, creating a blue Times New Roman footer via Formatte... |
| [add-confidential-footer-to-pdf](./add-confidential-footer-to-pdf.cs) | Add Black Confidential Footer to PDF using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddFooter` | Demonstrates binding a PDF with PdfFileStamp, creating a black "Company Confidential" footer via ... |
| [add-dark-green-georgia-header](./add-dark-green-georgia-header.cs) | Add Dark Green Georgia Header to PDF | `PdfFileStamp`, `BindPdf`, `FormattedText` | Shows how to bind a PDF with PdfFileStamp, create a dark‑green Georgia header using FormattedText... |
| [add-dark-red-footer-pdffilestamp](./add-dark-red-footer-pdffilestamp.cs) | Add Dark Red Tahoma Footer to PDF with PdfFileStamp | `PdfFileStamp`, `BindPdf`, `FormattedText` | Demonstrates loading a PDF, creating a dark‑red Tahoma footer using FormattedText, and stamping i... |
| [add-footer-image-to-pdf](./add-footer-image-to-pdf.cs) | Add Footer Image to PDF Using PdfFileStamp | `PdfFileStamp`, `Stamp`, `BindPdf` | Shows how to load a PDF with PdfFileStamp, create an image stamp positioned at the bottom as a fo... |
| [add-footer-image-to-pdf__v2](./add-footer-image-to-pdf__v2.cs) | Add Footer Image Stamp to PDF Using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `Stamp` | Demonstrates binding a PDF, creating an image stamp from a TIF file via FileStream, positioning i... |
| [add-footer-image-to-pdf__v3](./add-footer-image-to-pdf__v3.cs) | Add Footer Image to PDF Using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `Stamp` | Shows how to bind a PDF, stamp a footer image from a FileStream with a 3‑point bottom margin, and... |
| [add-footer-to-pdf-using-pdffilestamp](./add-footer-to-pdf-using-pdffilestamp.cs) | Add Footer to PDF Using PdfFileMend and FormattedText | `PdfFileInfo`, `BindPdf`, `AddText` | Demonstrates how to bind an existing PDF, create a multi‑line footer with FormattedText, and appl... |
| [add-gray-footer-to-pdf](./add-gray-footer-to-pdf.cs) | Add Gray Footer to PDF Using PdfFileStamp | `BindPdf`, `AddFooter`, `Save` | Demonstrates how to bind a PDF with PdfFileStamp, create a gray "Internal Use Only" footer using ... |
| [add-gray-helvetica-footer-to-pdf](./add-gray-helvetica-footer-to-pdf.cs) | Add Gray Helvetica Footer to PDF using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `FormattedText` | Demonstrates loading a PDF with PdfFileStamp, creating a gray Helvetica footer via FormattedText ... |
| [add-green-helvetica-header-to-pdf](./add-green-helvetica-header-to-pdf.cs) | Add Green Helvetica Header to PDF using PdfFileStamp | `PdfFileStamp`, `FormattedText`, `FontStyle` | Shows how to bind a PDF with PdfFileStamp, create a green Helvetica header via FormattedText, add... |
| [add-green-times-new-roman-header](./add-green-times-new-roman-header.cs) | Add Green Times New Roman Header to PDF | `PdfFileStamp`, `BindPdf`, `FormattedText` | Demonstrates loading a PDF with PdfFileStamp, creating a green Times New Roman header via Formatt... |
| [add-header-image-to-pdf-using-pdffilestamp](./add-header-image-to-pdf-using-pdffilestamp.cs) | Add Header Image to PDF Using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddHeader` | Demonstrates how to bind an existing PDF, add a header image from a TIFF file with a top margin o... |
| [add-header-image-to-pdf-using-pdffilestamp__v2](./add-header-image-to-pdf-using-pdffilestamp__v2.cs) | Add Header Image to PDF Using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddHeader` | Demonstrates how to bind a PDF, add a header image from a TIFF file via FileStream with a top mar... |
| [add-header-image-to-pdf](./add-header-image-to-pdf.cs) | Add Header Image to PDF Using PdfFileStamp | `Document`, `Page`, `PdfFileStamp` | Demonstrates how to bind a PDF, create an image stamp from a FileStream, position it as a header ... |
| [add-header-image-to-pdf__v2](./add-header-image-to-pdf__v2.cs) | Add Header Image to PDF Using PdfFileStamp | `PdfFileInfo`, `Stamp`, `PdfFileStamp` | Demonstrates how to load a PDF with PdfFileStamp, create a background stamp containing an image, ... |
| [add-header-image-to-pdf__v3](./add-header-image-to-pdf__v3.cs) | Add Header Image to PDF Using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddHeader` | Demonstrates how to bind an existing PDF, insert a header image from a BMP file via a FileStream ... |
| [add-header-image-to-pdf__v4](./add-header-image-to-pdf__v4.cs) | Add Header Image to PDF Using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddHeader` | Shows how to bind an existing PDF, insert a header image from a file stream with a top margin, an... |
| [add-header-to-pdf-using-pdffilestamp](./add-header-to-pdf-using-pdffilestamp.cs) | Add Header to PDF Using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddHeader` | Demonstrates binding an existing PDF, creating a multi‑line formatted header, adding it with a to... |
| [add-image-footer-to-pdf](./add-image-footer-to-pdf.cs) | Add Image Footer to PDF Using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddFooter` | Demonstrates how to bind a PDF with PdfFileStamp, add an image footer from a file stream with a 4... |
| [add-image-header-to-pdf](./add-image-header-to-pdf.cs) | Add Logo Header to PDF Using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `Stamp` | Shows how to bind a PDF, create an image stamp from a logo file stream, position it as a top‑left... |
| [add-image-header-to-pdf__v2](./add-image-header-to-pdf__v2.cs) | Add Image Header to PDF Using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddHeader` | Shows how to bind an existing PDF, insert an image header from a FileStream with a top margin, an... |
| [add-image-header-to-pdf__v3](./add-image-header-to-pdf__v3.cs) | Replace PDF Header with Image Using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddHeader` | Shows how to bind a PDF, replace its header on every page with an image loaded from a FileStream ... |
| [add-japanese-header-to-pdf](./add-japanese-header-to-pdf.cs) | Add Japanese Header to PDF using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddHeader` | Demonstrates loading a PDF with PdfFileStamp, creating a FormattedText header containing Japanese... |
| [add-magenta-draft-footer-to-pdf](./add-magenta-draft-footer-to-pdf.cs) | Add Magenta Draft Footer to PDF using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddStamp` | Demonstrates how to bind a PDF, create a formatted magenta "Draft" footer with a 5‑point bottom m... |
| [add-maroon-verdana-footer-to-pdf](./add-maroon-verdana-footer-to-pdf.cs) | Add Maroon Verdana Footer to PDF with PdfFileStamp | `Document`, `PdfFileStamp`, `FormattedText` | Demonstrates loading a PDF, creating a FormattedText footer in maroon Verdana, adding it with a b... |
| [add-navy-calibri-header-to-pdf](./add-navy-calibri-header-to-pdf.cs) | Add Navy Header to PDF with PdfFileStamp | `PdfFileStamp`, `FormattedText`, `EncodingType` | Shows how to load a PDF, create a navy-colored formatted text header, add it to each page with a ... |
| [add-orange-arial-footer-to-pdf](./add-orange-arial-footer-to-pdf.cs) | Add Orange Arial Footer to PDF | `PdfFileStamp`, `BindPdf`, `FormattedText` | Demonstrates loading a PDF with PdfFileStamp, creating an orange Arial footer using FormattedText... |
| [add-orange-symbol-header-pdf](./add-orange-symbol-header-pdf.cs) | Add Orange Symbol Header to PDF using PdfFileStamp | `PdfFileStamp`, `BindPdf`, `AddHeader` | Shows how to load a PDF with PdfFileStamp, create an orange Symbol‑font header using FormattedTex... |
| ... | | | *and 4 more files* |

## Category Statistics
- Total examples: 34

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-headers-and-footers patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-31 | Run: `20261231_165511_3fd30d`
<!-- AUTOGENERATED:END -->
