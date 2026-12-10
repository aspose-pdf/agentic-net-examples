---
name: facades-merging
description: C# examples for facades-merging using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-merging

> **Facades merging** in PDF using C# / .NET -- **55** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-merging** category.
This folder contains standalone C# examples for facades-merging operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-merging**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (52/55 files) ← category-specific
- `using Aspose.Pdf;` (16/55 files)
- `using Aspose.Pdf.Drawing;` (11/55 files)
- `using Aspose.Pdf.Text;` (4/55 files)
- `using Aspose.Pdf.Annotations;` (2/55 files)
- `using Aspose.Pdf.Devices;` (1/55 files)
- `using System;` (55/55 files)
- `using System.IO;` (55/55 files)
- `using System.Collections.Generic;` (11/55 files)
- `using System.Linq;` (3/55 files)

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
| [append-disclaimer-pdf-to-report](./append-disclaimer-pdf-to-report.cs) | Append Disclaimer PDF to Report | `Document`, `PageCollection`, `Insert` | Shows how to load a report PDF and a disclaimer PDF with Aspose.Pdf, append the disclaimer pages ... |
| [append-pdf-pages-using-aspose-pdf](./append-pdf-pages-using-aspose-pdf.cs) | Append PDF Pages to Another PDF | `Document`, `Pages`, `Insert` | Demonstrates how to load two PDF documents with Aspose.Pdf, append all pages from a source PDF to... |
| [append-watermark-pdf](./append-watermark-pdf.cs) | Append Watermark PDF to Existing PDF | `PdfFileEditor`, `Concatenate` | Demonstrates verifying input files and using Aspose.Pdf.Facades.PdfFileEditor to concatenate a so... |
| [concatenate-multiple-pdfs-from-streams](./concatenate-multiple-pdfs-from-streams.cs) | Concatenate Multiple PDFs from Streams | `PdfFileEditor`, `Concatenate` | Shows how to merge three PDF files by opening each as a stream, using Aspose.Pdf.Facades.PdfFileE... |
| [concatenate-multiple-pdfs__v3](./concatenate-multiple-pdfs__v3.cs) | Concatenate Multiple PDFs into a Single Document | `PdfFileEditor`, `Concatenate` | Demonstrates how to merge several PDF files into one combined PDF using Aspose.Pdf's PdfFileEdito... |
| [concatenate-multiple-pdfs__v4](./concatenate-multiple-pdfs__v4.cs) | Concatenate Multiple PDFs into a Single Document | `PdfFileEditor`, `Concatenate` | Demonstrates how to merge five PDF files into one using Aspose.Pdf.Facades.PdfFileEditor.Concaten... |
| [concatenate-multiple-pdfs__v5](./concatenate-multiple-pdfs__v5.cs) | Concatenate Multiple PDFs into a Single Document | `PdfFileEditor`, `Concatenate` | Shows how to merge three PDF files into one using Aspose.Pdf's PdfFileEditor.Concatenate method. |
| [concatenate-multiple-pdfs__v6](./concatenate-multiple-pdfs__v6.cs) | Concatenate Multiple PDFs into a Single Document | `PdfFileEditor`, `Concatenate` | Demonstrates merging several PDF files by opening them as streams and using Aspose.Pdf.Facades.Pd... |
| [concatenate-multiple-pdfs__v7](./concatenate-multiple-pdfs__v7.cs) | Concatenate Multiple PDFs into a Single Document | `PdfFileEditor`, `Concatenate` | Shows how to collect PDF files from a folder, sort them, and merge them into one PDF using Aspose... |
| [concatenate-pdfs-add-cover-page](./concatenate-pdfs-add-cover-page.cs) | Concatenate PDFs and Insert Cover Page | `PdfFileEditor`, `Concatenate`, `Document` | Demonstrates merging two PDF files and then prepending a cover PDF using Aspose.Pdf's PdfFileEdit... |
| [concatenate-pdfs-add-link-annotation](./concatenate-pdfs-add-link-annotation.cs) | Concatenate PDFs and Add Internal Link Annotation | `PdfFileEditor`, `Concatenate`, `UniqueSuffix` | Demonstrates how to merge two PDF files using PdfFileEditor, set a unique suffix for temporary fi... |
| [concatenate-pdfs-add-page-number-stamps](./concatenate-pdfs-add-page-number-stamps.cs) | Concatenate PDFs and Add Page Number Stamps | `PdfFileEditor`, `Concatenate`, `Document` | Shows how to merge two PDF files using PdfFileEditor and then stamp each page with its page numbe... |
| [concatenate-pdfs-add-text-stamp](./concatenate-pdfs-add-text-stamp.cs) | Concatenate PDFs and Add Text Stamp | `PdfFileEditor`, `Concatenate`, `Document` | Demonstrates how to merge two PDF files using PdfFileEditor, then place a custom text stamp on th... |
| [concatenate-pdfs-append-blank-page](./concatenate-pdfs-append-blank-page.cs) | Concatenate PDFs and Append a Blank Page | `PdfFileEditor`, `Concatenate`, `Document` | Demonstrates merging two PDF files with PdfFileEditor, then loading the merged document, adding a... |
| [concatenate-pdfs-from-streams](./concatenate-pdfs-from-streams.cs) | Concatenate PDFs from Streams using PdfFileEditor | `PdfFileEditor`, `Concatenate` | Demonstrates how to merge two PDF files by reading them as streams, concatenating them with Aspos... |
| [concatenate-pdfs-insert-blank-page](./concatenate-pdfs-insert-blank-page.cs) | Concatenate PDFs and Insert a Blank Page | `PdfFileEditor`, `Concatenate`, `Document` | Demonstrates how to merge multiple PDF streams using PdfFileEditor, add a placeholder PDF for mis... |
| [concatenate-pdfs-insert-blank-page__v2](./concatenate-pdfs-insert-blank-page__v2.cs) | Concatenate PDFs and Insert a Blank Page | `PdfFileEditor`, `Concatenate`, `Document` | Demonstrates how to merge two PDF files using PdfFileEditor, then load the merged document, inser... |
| [concatenate-pdfs-to-memorystream](./concatenate-pdfs-to-memorystream.cs) | Concatenate PDFs and Copy to MemoryStream | `PdfFileEditor`, `Concatenate` | Demonstrates loading two PDF files via FileStream, merging them with Aspose.Pdf.Facades.PdfFileEd... |
| [concatenate-pdfs-unique-form-fields](./concatenate-pdfs-unique-form-fields.cs) | Concatenate PDFs with Unique Form Field Names | `PdfFileEditor`, `KeepFieldsUnique`, `UniqueSuffix` | Demonstrates merging two PDF files while ensuring form fields remain unique by setting KeepFields... |
| [concatenate-pdfs-using-filestream-memory](./concatenate-pdfs-using-filestream-memory.cs) | Concatenate PDFs Using FileStream and MemoryStream | `PdfFileEditor`, `Concatenate` | Shows how to open two PDF files with FileStream, merge them using Aspose.Pdf.Facades.PdfFileEdito... |
| [concatenate-two-pdfs-using-streams](./concatenate-two-pdfs-using-streams.cs) | Concatenate Two PDFs Using Streams | `PdfFileEditor`, `Concatenate` | Shows how to merge two PDF files into a single document by opening them as file streams and calli... |
| [concatenate-two-pdfs](./concatenate-two-pdfs.cs) | Concatenate Two PDFs into a Single Document | `PdfFileEditor`, `Concatenate` | Demonstrates how to merge two PDF files into one using Aspose.Pdf's PdfFileEditor.Concatenate met... |
| [concatenate-two-pdfs__v2](./concatenate-two-pdfs__v2.cs) | Concatenate Two PDFs Using PdfFileEditor | `PdfFileEditor`, `Concatenate` | Demonstrates opening two PDF files with FileStream, merging them using Aspose.Pdf.Facades.PdfFile... |
| [concatenate-two-pdfs__v3](./concatenate-two-pdfs__v3.cs) | Concatenate Two PDFs with Aspose.Pdf | `PdfFileEditor`, `Concatenate` | Demonstrates how to merge two PDF files into a single document using Aspose.Pdf's PdfFileEditor c... |
| [merge-images-horizontal-to-jpeg](./merge-images-horizontal-to-jpeg.cs) | Merge Images Horizontally into a JPEG | `PdfConverter`, `ImageMergeMode`, `ImageFormat` | Creates a list of image streams, merges them side‑by‑side using PdfConverter.MergeImages with Ima... |
| [merge-images-horizontal](./merge-images-horizontal.cs) | Merge Multiple Images Horizontally into a JPEG | `PdfConverter`, `MergeImages`, `ImageFormat` | Demonstrates how to combine several image streams into a single JPEG image arranged side‑by‑side ... |
| [merge-images-horizontally-to-jpeg](./merge-images-horizontally-to-jpeg.cs) | Merge Multiple Images Horizontally into a JPEG | `PdfConverter`, `ImageMergeMode`, `ImageFormat` | Shows how to open image files as streams, merge them horizontally using PdfConverter.MergeImages ... |
| [merge-images-vertically-into-jpeg](./merge-images-vertically-into-jpeg.cs) | Merge Images Vertically into a JPEG | `PdfConverter`, `MergeImages`, `ImageFormat` | Shows how to open image files as streams, collect them in a List<Stream>, and use Aspose.Pdf's Pd... |
| [merge-images-vertically-to-jpeg](./merge-images-vertically-to-jpeg.cs) | Merge Images Vertically into a JPEG | `PdfConverter`, `MergeImages`, `ImageFormat` | Shows how to open image files as streams, merge them vertically using Aspose.Pdf.Facades.PdfConve... |
| [merge-images-vertically-to-jpeg__v2](./merge-images-vertically-to-jpeg__v2.cs) | Merge Multiple Images Vertically into a JPEG | `PdfConverter`, `ImageMergeMode`, `ImageFormat` | Shows how to open image files as streams, merge them vertically using PdfConverter.MergeImages wi... |
| ... | | | *and 25 more files* |

## Category Statistics
- Total examples: 55

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-merging patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-11-28 | Run: `20261128_210955_8126ec`
<!-- AUTOGENERATED:END -->
