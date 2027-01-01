---
name: facades-merging
description: C# examples for facades-merging using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-merging

> **Facades merging** in PDF using C# / .NET -- **56** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-merging** category.
This folder contains standalone C# examples for facades-merging operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-merging**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (51/56 files) ← category-specific
- `using Aspose.Pdf;` (17/56 files)
- `using Aspose.Pdf.Drawing;` (12/56 files)
- `using Aspose.Pdf.Text;` (4/56 files)
- `using Aspose.Pdf.Annotations;` (2/56 files)
- `using System;` (56/56 files)
- `using System.IO;` (56/56 files)
- `using System.Collections.Generic;` (14/56 files)
- `using System.Linq;` (2/56 files)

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
| [append-pdf-pages-using-aspose-pdf](./append-pdf-pages-using-aspose-pdf.cs) | Append Pages from One PDF to Another | `Document`, `PageCollection`, `Insert` | Shows how to load two PDF documents with Aspose.Pdf, append all pages from the second PDF to the ... |
| [append-watermark-pdf](./append-watermark-pdf.cs) | Append Watermark PDF to Existing PDF | `Document`, `Pages`, `Insert` | Shows how to load two PDFs with Aspose.Pdf, append all pages of a watermark PDF to the end of ano... |
| [concatenate-multiple-pdfs-from-streams](./concatenate-multiple-pdfs-from-streams.cs) | Merge Multiple PDFs Using PdfFileEditor Concatenate | `PdfFileEditor`, `Concatenate` | Shows how to load three PDF streams into memory and merge them into a single PDF file using Aspos... |
| [concatenate-multiple-pdfs__v3](./concatenate-multiple-pdfs__v3.cs) | Concatenate Multiple PDFs into a Single Document | `PdfFileEditor`, `Concatenate` | Demonstrates how to merge three separate PDF files into one combined PDF using Aspose.Pdf.Facades... |
| [concatenate-multiple-pdfs__v4](./concatenate-multiple-pdfs__v4.cs) | Concatenate Multiple PDFs into a Single Document | `PdfFileEditor`, `Concatenate` | Demonstrates how to merge five PDF files into one PDF using Aspose.Pdf.Facades.PdfFileEditor. |
| [concatenate-multiple-pdfs__v5](./concatenate-multiple-pdfs__v5.cs) | Concatenate Multiple PDFs into a Single Document | `PdfFileEditor`, `Concatenate` | Demonstrates how to merge several PDF files into one using Aspose.Pdf.Facades.PdfFileEditor.Conca... |
| [concatenate-multiple-pdfs__v6](./concatenate-multiple-pdfs__v6.cs) | Concatenate PDF Streams and Save Merged PDF | `PdfFileEditor`, `Concatenate` | Demonstrates how to merge multiple PDF files by loading them into memory streams and using Aspose... |
| [concatenate-multiple-pdfs__v7](./concatenate-multiple-pdfs__v7.cs) | Merge Multiple PDFs into a Single Document | `PdfFileEditor`, `Concatenate` | Shows how to collect all PDF files from a folder, concatenate them using Aspose.Pdf.Facades.PdfFi... |
| [concatenate-pdfs-add-cover-page](./concatenate-pdfs-add-cover-page.cs) | Concatenate PDFs and Insert Cover Page | `PdfFileEditor`, `Concatenate`, `Insert` | Demonstrates merging two PDFs into a single document and then prepending a cover PDF using Aspose... |
| [concatenate-pdfs-add-link-annotation](./concatenate-pdfs-add-link-annotation.cs) | Concatenate PDFs and Add Internal Link | `PdfFileEditor`, `UniqueSuffix`, `Concatenate` | Shows how to merge two PDF files using PdfFileEditor, set a unique suffix for temporary files, an... |
| [concatenate-pdfs-add-page-number-stamps](./concatenate-pdfs-add-page-number-stamps.cs) | Concatenate PDFs and Add Page Number Stamps | `PdfFileEditor`, `Concatenate`, `Document` | Demonstrates how to merge two PDF files using PdfFileEditor, then iterate through the combined do... |
| [concatenate-pdfs-add-text-stamp](./concatenate-pdfs-add-text-stamp.cs) | Merge PDFs and Apply a Text Stamp | `PdfFileEditor`, `Concatenate`, `Document` | The example concatenates two PDF files using PdfFileEditor, then loads the merged document, adds ... |
| [concatenate-pdfs-append-blank-page](./concatenate-pdfs-append-blank-page.cs) | Concatenate PDFs and Append a Blank Page | `PdfFileEditor`, `Concatenate`, `Document` | Demonstrates merging two PDF files with PdfFileEditor, then loading the merged document, adding a... |
| [concatenate-pdfs-from-streams](./concatenate-pdfs-from-streams.cs) | Concatenate PDFs from Streams using PdfFileEditor | `PdfFileEditor`, `Concatenate` | Demonstrates how to merge two PDF files by passing their FileStreams to PdfFileEditor.Concatenate... |
| [concatenate-pdfs-insert-blank-page](./concatenate-pdfs-insert-blank-page.cs) | Concatenate PDFs and Insert a Blank Page | `Document`, `Pages`, `Add` | Shows how to load multiple PDF files, merge them into a single document, insert an empty page aft... |
| [concatenate-pdfs-insert-blank-page__v2](./concatenate-pdfs-insert-blank-page__v2.cs) | Merge PDFs and Insert a Blank Page | `PdfFileEditor`, `Concatenate`, `Document` | Demonstrates how to concatenate two PDF files using PdfFileEditor, then load the merged document,... |
| [concatenate-pdfs-to-memorystream](./concatenate-pdfs-to-memorystream.cs) | Concatenate Two PDFs Using PdfFileEditor | `PdfFileEditor`, `Concatenate` | Shows how to load two PDF files via FileStream, merge them with Aspose.Pdf.Facades.PdfFileEditor,... |
| [concatenate-pdfs-unique-form-fields](./concatenate-pdfs-unique-form-fields.cs) | Concatenate PDFs with Unique Form Field Names | `PdfFileEditor`, `KeepFieldsUnique`, `UniqueSuffix` | Demonstrates merging two PDF documents using PdfFileEditor while keeping form fields with identic... |
| [concatenate-pdfs-using-filestream-memory](./concatenate-pdfs-using-filestream-memory.cs) | Concatenate Two PDFs into a MemoryStream | `PdfFileEditor`, `Concatenate` | Demonstrates opening two PDF files with FileStream, merging them using Aspose.Pdf.Facades.PdfFile... |
| [concatenate-two-pdfs-using-streams](./concatenate-two-pdfs-using-streams.cs) | Concatenate Two PDFs Using Streams | `PdfFileEditor`, `Concatenate` | Shows how to merge two PDF files into a single document by opening them as read‑only streams and ... |
| [concatenate-two-pdfs](./concatenate-two-pdfs.cs) | Merge Two PDFs Using PdfFileEditor | `PdfFileEditor`, `Concatenate` | Demonstrates how to concatenate two PDF files into a single merged PDF using Aspose.Pdf's PdfFile... |
| [concatenate-two-pdfs__v2](./concatenate-two-pdfs__v2.cs) | Merge Two PDFs Using PdfFileEditor | `PdfFileEditor`, `Concatenate` | Demonstrates loading two PDF files with FileStream, concatenating them using Aspose.Pdf.Facades.P... |
| [concatenate-two-pdfs__v3](./concatenate-two-pdfs__v3.cs) | Concatenate Two PDFs into a Single Document | `PdfFileEditor`, `Concatenate` | Demonstrates how to merge two existing PDF files into one using Aspose.Pdf.Facades.PdfFileEditor ... |
| [merge-images-horizontal-to-jpeg](./merge-images-horizontal-to-jpeg.cs) | Merge Images Horizontally into a JPEG | `PdfConverter`, `MergeImages`, `ImageMergeMode` | Shows how to load image files as streams, merge them horizontally using PdfConverter.MergeImages,... |
| [merge-images-horizontal](./merge-images-horizontal.cs) | Merge Multiple Images Horizontally into a JPEG | `PdfConverter`, `MergeImages`, `ImageFormat` | Demonstrates how to merge several image streams into a single JPEG image using Aspose.Pdf's PdfCo... |
| [merge-images-horizontally-to-jpeg](./merge-images-horizontally-to-jpeg.cs) | Merge Multiple Images Horizontally into a JPEG | `PdfConverter`, `ImageMergeMode`, `ImageFormat` | Demonstrates how to open image files as streams, merge them side‑by‑side using Aspose.Pdf's PdfCo... |
| [merge-images-vertically-into-jpeg](./merge-images-vertically-into-jpeg.cs) | Merge Multiple Images Vertically into a JPEG | `PdfConverter`, `MergeImages`, `ImageFormat` | The example reads image files from a folder as FileStreams, adds them to a List<Stream>, and uses... |
| [merge-images-vertically-to-jpeg](./merge-images-vertically-to-jpeg.cs) | Merge Multiple Images Vertically into a JPEG | `PdfConverter`, `MergeImages`, `ImageMergeMode` | Opens image files as streams, merges them vertically using Aspose.Pdf's PdfConverter.MergeImages,... |
| [merge-images-vertically-to-jpeg__v2](./merge-images-vertically-to-jpeg__v2.cs) | Merge Images Vertically into a JPEG | `PdfConverter`, `MergeImages`, `ImageFormat` | Shows how to open image files as streams, merge them vertically using PdfConverter.MergeImages wi... |
| ... | | | *and 26 more files* |

## Category Statistics
- Total examples: 56

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-merging patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-31 | Run: `20261231_215248_696991`
<!-- AUTOGENERATED:END -->
