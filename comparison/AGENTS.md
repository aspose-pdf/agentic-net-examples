---
name: comparison
description: C# examples for comparison using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - comparison

> **Comparison** in PDF using C# / .NET -- **32** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **comparison** category.
This folder contains standalone C# examples for comparison operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **comparison**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (32/32 files) ← category-specific
- `using Aspose.Pdf.Comparison;` (32/32 files) ← category-specific
- `using Aspose.Pdf.Devices;` (7/32 files)
- `using System;` (32/32 files)
- `using System.IO;` (32/32 files)
- `using System.Collections.Generic;` (10/32 files)
- `using System.Drawing;` (6/32 files)
- `using System.Drawing.Imaging;` (6/32 files)
- `using System.Linq;` (2/32 files)
- `using System.Text.Json;` (2/32 files)

## Common Code Pattern

Most files follow this pattern:

```csharp
using (Document doc = new Document("input.pdf"))
{
    // ... operations ...
}
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [compare-pdf-pages-save-difference-png](./compare-pdf-pages-save-difference-png.cs) | Generate Difference Image Between PDF Pages | `Document`, `GraphicalPdfComparer`, `Resolution` | Loads two PDF files, compares selected pages using Aspose.Pdf's GraphicalPdfComparer, and saves t... |
| [compare-pdf-pages-to-png-diff](./compare-pdf-pages-to-png-diff.cs) | Generate Visual PDF Difference Image with Custom Threshold a... | `Document`, `GraphicalPdfComparer`, `ImagesDifference` | Loads two PDFs, configures a GraphicalPdfComparer with a 5% pixel change threshold, custom green ... |
| [compare-pdf-text-to-markdown-excluding-tables](./compare-pdf-text-to-markdown-excluding-tables.cs) | Generate Markdown Diff of PDFs Excluding Tables | `Document`, `CompareFlatDocuments`, `ComparisonOptions` | Loads two PDF files, compares their text as flat documents while ignoring tables, and saves the d... |
| [compare-pdfs-excluding-tables-json-diff](./compare-pdfs-excluding-tables-json-diff.cs) | Compare PDFs Excluding Tables and Export Diff as JSON | `Document`, `ComparisonOptions`, `CompareDocumentsPageByPage` | Demonstrates loading two PDF files, configuring ComparisonOptions to exclude tables, performing a... |
| [compare-pdfs-export-diff-statistics-json](./compare-pdfs-export-diff-statistics-json.cs) | Compare Two PDFs and Export Comparison Statistics to JSON | `Document`, `CompareDocumentsPageByPage`, `ComparisonOptions` | Loads two PDF files, performs a page‑by‑page text comparison using Aspose.Pdf, gathers difference... |
| [compare-pdfs-ignore-spaces](./compare-pdfs-ignore-spaces.cs) | Compare Two PDFs Side‑by‑Side Ignoring Spaces | `Document`, `SideBySideComparisonOptions`, `ComparisonMode` | Demonstrates loading two PDF documents, configuring a side‑by‑side comparison to ignore whitespac... |
| [compare-pdfs-insert-first-html-report](./compare-pdfs-insert-first-html-report.cs) | Compare PDFs with Insert-First Priority and Generate HTML Re... | `Document`, `ComparisonOptions`, `EditOperationsOrder` | Demonstrates loading two PDF files, configuring comparison to prioritize insert operations, perfo... |
| [compare-pdfs-markdown-diff](./compare-pdfs-markdown-diff.cs) | Generate Markdown Diff for PDFs Using Flat Text Comparison | `Document`, `ComparisonOptions`, `CompareDocumentsPageByPage` | Loads two PDF files, performs a flat‑text comparison page by page with Aspose.Pdf.Comparison, and... |
| [compare-pdfs-page-by-page-exclude-areas-json-diff](./compare-pdfs-page-by-page-exclude-areas-json-diff.cs) | Compare PDFs Page‑by‑Page with Exclusion Areas and Save JSON... | `Document`, `ComparisonOptions`, `CompareDocumentsPageByPage` | Loads two PDF documents, defines exclusion rectangles for the first file, compares them page by p... |
| [compare-pdfs-page-by-page-html-diff](./compare-pdfs-page-by-page-html-diff.cs) | Compare PDFs Page‑by‑Page and Generate HTML Diff | `Document`, `ComparisonOptions`, `CompareDocumentsPageByPage` | Loads two PDF files, compares their text content page by page within a defined rectangle, and sav... |
| [compare-pdfs-page-by-page-json-diff](./compare-pdfs-page-by-page-json-diff.cs) | Compare Two PDFs Page‑by‑Page and Export Diff as JSON | `Document`, `CompareDocumentsPageByPage`, `ComparisonOptions` | The example loads two PDF files, performs a textual page‑by‑page comparison using Aspose.Pdf.Comp... |
| [compare-pdfs-side-by-side-ignore-spaces](./compare-pdfs-side-by-side-ignore-spaces.cs) | Side‑by‑Side PDF Comparison Ignoring Spaces | `Document`, `Compare`, `SideBySideComparisonOptions` | Loads two PDF files, sets comparison options to show additional change marks and ignore whitespac... |
| [compare-pdfs-text-extraction-area-markdown-diff](./compare-pdfs-text-extraction-area-markdown-diff.cs) | Compare PDF Text Within a Specified Area and Generate Markdo... | `Document`, `Rectangle`, `ComparisonOptions` | The example loads two PDF documents, defines a rectangular extraction area, compares their text p... |
| [compare-two-pdfs-side-by-side](./compare-two-pdfs-side-by-side.cs) | Side-by-Side PDF Comparison | `Document`, `SideBySidePdfComparer`, `Compare` | Demonstrates loading two PDF files, performing a side‑by‑side comparison with default options usi... |
| [generate-pdf-comparison-report](./generate-pdf-comparison-report.cs) | Generate PDF Comparison Report | `Document`, `GraphicalPdfComparer`, `CompareDocumentsToPdf` | Loads two PDF files, compares them using Aspose.Pdf's GraphicalPdfComparer, and saves a visual co... |
| [generate-png-diff-between-two-pdfs](./generate-png-diff-between-two-pdfs.cs) | Create PNG Diff of Two PDFs Using GraphicalPdfComparer | `Document`, `GraphicalPdfComparer`, `ComparePagesToImage` | Loads two PDF files, compares their first pages with Aspose.Pdf's GraphicalPdfComparer (using a g... |
| [generate-png-diff-between-two-pdfs__v2](./generate-png-diff-between-two-pdfs__v2.cs) | Generate PNG Difference Image for Two PDFs | `Document`, `GraphicalPdfComparer`, `Resolution` | Loads two PDF files, configures a GraphicalPdfComparer with 150 DPI resolution, compares the firs... |
| [generate-red-highlight-png-diff-first-pages](./generate-red-highlight-png-diff-first-pages.cs) | Generate Red-Highlight Diff Image for PDF Pages | `Document`, `GraphicalPdfComparer`, `ComparePagesToImage` | Loads two PDF files, compares their first pages using GraphicalPdfComparer, and saves a PNG image... |
| [generate-visual-difference-image-between-two-pdfs](./generate-visual-difference-image-between-two-pdfs.cs) | Generate PDF Difference Image (Red/White) | `Document`, `GraphicalPdfComparer`, `ImagesDifference` | Loads two PDF files, compares their first pages using Aspose.Pdf's graphical comparer, creates a ... |
| [pdf-diff-300dpi-png](./pdf-diff-300dpi-png.cs) | Create PDF Page Difference Image at 300 DPI | `Document`, `GraphicalPdfComparer`, `Resolution` | Loads two PDF files, configures GraphicalPdfComparer to use a 300 DPI resolution, generates a vis... |
| [pdf-flat-text-comparison-delete-first-markdown](./pdf-flat-text-comparison-delete-first-markdown.cs) | Flat Text PDF Comparison with Delete-First Priority and Mark... | `Document`, `ComparisonOptions`, `EditOperationsOrder` | The example loads two PDF documents, configures the comparison to prioritize delete operations, p... |
| [pdf-visual-diff-blue-png](./pdf-visual-diff-blue-png.cs) | Create PNG Diff of Two PDFs with Blue Highlight | `Document`, `GraphicalPdfComparer`, `ComparePagesToImage` | Loads two PDF files, compares their first pages using Aspose.Pdf's GraphicalPdfComparer with a bl... |
| [render-pdf-page-to-png](./render-pdf-page-to-png.cs) | Extract Destination Page Image from PDF Comparison | `Document`, `GraphicalPdfComparer`, `ImagesDifference` | Loads two PDF files, compares a specific page using GraphicalPdfComparer, retrieves the destinati... |
| [side-by-side-pdf-comparison-additional-change-mark...](./side-by-side-pdf-comparison-additional-change-marks.cs) | Side‑by‑Side PDF Comparison with Change Marks | `Document`, `SideBySideComparisonOptions`, `AdditionalChangeMarks` | Loads two PDF files, configures side‑by‑side comparison options to include additional change mark... |
| [side-by-side-pdf-comparison-exclude-areas](./side-by-side-pdf-comparison-exclude-areas.cs) | Side-by-Side PDF Comparison with Excluded Areas | `Document`, `Rectangle`, `SideBySideComparisonOptions` | Shows how to load two PDFs, define exclusion rectangles for the second document, perform a side‑b... |
| [side-by-side-pdf-comparison-excluded-areas](./side-by-side-pdf-comparison-excluded-areas.cs) | Side-by-Side PDF Comparison with Excluded Areas | `Document`, `Rectangle`, `SideBySideComparisonOptions` | Demonstrates loading two PDFs, defining exclusion rectangles for the first document, and performi... |
| [side-by-side-pdf-comparison-no-additional-marks](./side-by-side-pdf-comparison-no-additional-marks.cs) | Side‑by‑Side PDF Comparison without Change Marks | `Document`, `SideBySideComparisonOptions`, `SideBySidePdfComparer` | Loads two PDF files, disables additional change‑mark annotations, compares them side‑by‑side, and... |
| [side-by-side-pdf-comparison-no-additional-marks__v...](./side-by-side-pdf-comparison-no-additional-marks__v2.cs) | Compare Two PDFs Side‑by‑Side without Additional Change Mark... | `Document`, `SideBySideComparisonOptions`, `Compare` | Loads two PDF files, disables additional change marks, compares them using Aspose.Pdf's side‑by‑s... |
| [side-by-side-pdf-comparison](./side-by-side-pdf-comparison.cs) | Side-by-Side PDF Comparison with Change Marks | `Document`, `SideBySideComparisonOptions`, `Compare` | Loads two PDF files, enables AdditionalChangeMarks, performs a side‑by‑side comparison, and saves... |
| [side-by-side-pdf-comparison__v2](./side-by-side-pdf-comparison__v2.cs) | Create Side‑by‑Side PDF Comparison | `Document`, `Compare`, `SideBySideComparisonOptions` | Loads two PDF files, compares them page by page using Aspose.Pdf's side‑by‑side comparer, and sav... |
| ... | | | *and 2 more files* |

## Category Statistics
- Total examples: 32

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for comparison patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-18 | Run: `20261218_084355_d05add`
<!-- AUTOGENERATED:END -->
