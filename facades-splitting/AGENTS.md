---
name: facades-splitting
description: C# examples for facades-splitting using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-splitting

> **Facades splitting** in PDF using C# / .NET -- **34** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-splitting** category.
This folder contains standalone C# examples for facades-splitting operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-splitting**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (34/34 files) ← category-specific
- `using Aspose.Pdf;` (2/34 files)
- `using System;` (34/34 files)
- `using System.IO;` (34/34 files)
- `using System.Collections.Generic;` (2/34 files)
- `using System.Linq;` (1/34 files)

## Common Code Pattern

Most files in this category use `PdfFileEditor` from `Aspose.Pdf.Facades`:

```csharp
PdfFileEditor tool = new PdfFileEditor();
tool.BindPdf("input.pdf");
// ... PdfFileEditor operations ...
tool.Save("output.pdf");
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [extract-first-five-pages](./extract-first-five-pages.cs) | Extract First Five Pages from PDF | `PdfFileEditor`, `SplitToBulks` | Demonstrates how to extract pages 1‑5 from an existing PDF using Aspose.Pdf's PdfFileEditor.Split... |
| [extract-first-ten-pages-from-pdf](./extract-first-ten-pages-from-pdf.cs) | Extract First Ten Pages from PDF | `PdfFileEditor`, `Extract` | Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to extract pages 1‑10 from an existing P... |
| [extract-page-range-from-pdf__v6](./extract-page-range-from-pdf__v6.cs) | Extract Specific Page Range from PDF | `PdfFileEditor`, `Extract` | Shows how to extract pages 15 through 20 from an existing PDF and save them as a new PDF using As... |
| [extract-pages-15-to-end](./extract-pages-15-to-end.cs) | Extract Pages 15 to End Using PdfFileEditor.SplitToEnd | `PdfFileEditor`, `SplitToEnd` | Demonstrates how to use Aspose.Pdf's PdfFileEditor.SplitToEnd method to extract pages 15 through ... |
| [extract-pages-3-6-9-pdf](./extract-pages-3-6-9-pdf.cs) | Extract Pages 3, 6, and 9 from a PDF | `PdfFileEditor`, `Extract` | Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to extract specific pages (3, 6, and 9) ... |
| [extract-pages-one-to-three-from-a-pdf-into-a-new-p...](./extract-pages-one-to-three-from-a-pdf-into-a-new-pdf-using-pdffileeditor.extract.cs) | Extract Pages One To Three From A Pdf Into A New Pdf Using P... | `PdfFileEditor` | Extract Pages One To Three From A Pdf Into A New Pdf Using Pdffileeditor.Extract |
| [extract-pdf-pages-6-10](./extract-pdf-pages-6-10.cs) | Extract Specific Pages from PDF | `PdfFileEditor`, `Extract` | Shows how to extract pages 6 through 10 from an existing PDF file using Aspose.Pdf.Facades.PdfFil... |
| [extract-pdf-pages-using-pdffileeditor__v2](./extract-pdf-pages-using-pdffileeditor__v2.cs) | Extract Specific Pages from PDF using PdfFileEditor | `PdfFileEditor`, `Extract` | Shows how to extract pages 3 through 8 from an existing PDF file with Aspose.Pdf.Facades.PdfFileE... |
| [extract-specific-pages-pdf__v4](./extract-specific-pages-pdf__v4.cs) | Extract Specific Pages from PDF using PdfFileEditor | `PdfFileEditor`, `Extract` | Demonstrates how to extract selected pages (5, 7, and 9) from an existing PDF and save them as a ... |
| [split-first-10-pages-pdf](./split-first-10-pages-pdf.cs) | Split First 10 Pages from PDF | `PdfFileEditor`, `SplitFromFirst` | Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to extract the first ten pages of a PDF ... |
| [split-first-12-pages-pdf](./split-first-12-pages-pdf.cs) | Split First 12 Pages from PDF Using PdfFileEditor | `PdfFileEditor`, `SplitFromFirst` | Demonstrates opening a PDF as a stream, extracting the first twelve pages with PdfFileEditor.Spli... |
| [split-pdf-after-page-50](./split-pdf-after-page-50.cs) | Split PDF After Page 50 Using PdfFileEditor | `PdfFileEditor`, `SplitFromFirst`, `SplitToEnd` | Shows how to split a PDF into two documents—pages 1‑50 and pages 51‑end—by using Aspose.Pdf.Facad... |
| [split-pdf-from-page-12-to-end](./split-pdf-from-page-12-to-end.cs) | Split PDF from Page 12 to End | `PdfFileEditor`, `SplitToEnd` | Shows how to open a PDF with FileMode.Open, use Aspose.Pdf.Facades.PdfFileEditor.SplitToEnd to ex... |
| [split-pdf-from-page-25-to-end](./split-pdf-from-page-25-to-end.cs) | Split PDF from Page 25 to End Using PdfFileEditor | `PdfFileEditor`, `SplitToEnd` | Demonstrates how to extract pages 25 through the end of a PDF document and save them to a new fil... |
| [split-pdf-from-page-30-to-end](./split-pdf-from-page-30-to-end.cs) | Split PDF from Page 30 to End Using Streams | `PdfFileEditor`, `SplitToEnd` | Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor.SplitToEnd with input and output streams... |
| [split-pdf-from-page-40-to-end](./split-pdf-from-page-40-to-end.cs) | Split PDF from Page 40 to End | `PdfFileEditor`, `SplitToEnd` | Demonstrates using Aspose.Pdf.Facades.PdfFileEditor.SplitToEnd to extract pages starting at page ... |
| [split-pdf-from-page-to-end-using-streams](./split-pdf-from-page-to-end-using-streams.cs) | Split PDF from Specific Page to End Using Streams | `PdfFileEditor`, `SplitToEnd` | Demonstrates how to split a PDF starting at a given page and write the result to another stream u... |
| [split-pdf-from-page-to-end__v2](./split-pdf-from-page-to-end__v2.cs) | Split PDF from Specific Page to End | `PdfFileEditor`, `SplitToEnd` | Shows how to use Aspose.Pdf.Facades.PdfFileEditor.SplitToEnd to extract pages starting at a given... |
| [split-pdf-into-bulks](./split-pdf-into-bulks.cs) | Split PDF into Specified Page Ranges and Save as Separate PD... | `PdfFileEditor`, `SplitToBulks` | Shows how to define multiple page ranges, split a PDF into those bulks using PdfFileEditor.SplitT... |
| [split-pdf-into-individual-page-files](./split-pdf-into-individual-page-files.cs) | Split PDF into Individual Page Files | `PdfFileEditor`, `SplitToPages` | Demonstrates how to split a source PDF into separate one‑page PDF files using Aspose.Pdf's PdfFil... |
| [split-pdf-into-individual-page-files__v2](./split-pdf-into-individual-page-files__v2.cs) | Split PDF into Individual Page Files | `Document`, `PdfFileEditor`, `SplitToPages` | The example opens a PDF with a FileStream, determines the number of pages, and uses PdfFileEditor... |
| [split-pdf-into-individual-pages-from-stream](./split-pdf-into-individual-pages-from-stream.cs) | Split PDF into Individual Pages from Stream | `Document`, `PdfFileEditor`, `SplitToPages` | The example loads a PDF from a memory stream, saves it to a temporary file, and uses PdfFileEdito... |
| [split-pdf-into-individual-pages__v5](./split-pdf-into-individual-pages__v5.cs) | Split PDF into Individual Pages Using PdfFileEditor | `PdfFileEditor`, `SplitToPages` | Shows how to split a PDF into separate page PDFs by calling PdfFileEditor.SplitToPages and saving... |
| [split-pdf-into-individual-pages__v6](./split-pdf-into-individual-pages__v6.cs) | Split PDF into Individual Pages and Rename Files | `PdfFileEditor`, `SplitToPages` | Demonstrates how to split a PDF into separate page files using Aspose.Pdf.Facades.PdfFileEditor a... |
| [split-pdf-into-multiple-bulks__v2](./split-pdf-into-multiple-bulks__v2.cs) | Split PDF into Multiple Bulks by Page Ranges | `PdfFileEditor`, `SplitToBulks` | Shows how to split a PDF into separate bulk PDFs using defined page ranges with PdfFileEditor.Spl... |
| [split-pdf-into-multiple-bulks__v3](./split-pdf-into-multiple-bulks__v3.cs) | Split PDF into Multiple Bulks and Save as Separate Files | `PdfFileEditor`, `SplitToBulks` | Shows how to define page ranges, split a PDF into those bulks using PdfFileEditor.SplitToBulks, a... |
| [split-pdf-into-multiple-segments](./split-pdf-into-multiple-segments.cs) | Split PDF into Multiple Segments Using PdfFileEditor | `PdfFileEditor`, `SplitToBulks` | Demonstrates how to split a source PDF into several separate files by specifying page ranges and ... |
| [split-pdf-into-specified-bulks](./split-pdf-into-specified-bulks.cs) | Split PDF into Specified Bulks and Save as Separate Files | `PdfFileEditor`, `SplitToBulks` | Demonstrates how to define page ranges, split a PDF into multiple bulks using Aspose.Pdf.Facades.... |
| [split-pdf-into-three-page-ranges](./split-pdf-into-three-page-ranges.cs) | Split PDF into Three Page Ranges | `PdfFileEditor`, `SplitToBulks` | Demonstrates how to split a PDF into multiple page ranges using Aspose.Pdf.Facades.PdfFileEditor.... |
| [split-pdf-pages-1-15-using-pdffileeditor](./split-pdf-pages-1-15-using-pdffileeditor.cs) | Split PDF Pages 1-15 Using PdfFileEditor | `PdfFileEditor`, `SplitFromFirst` | Demonstrates how to split a PDF from the first page up to a specified end page (15) using Aspose.... |
| ... | | | *and 4 more files* |

## Category Statistics
- Total examples: 34

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-splitting patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-11-30 | Run: `20261130_235338_7729f8`
<!-- AUTOGENERATED:END -->
