---
name: extraction
description: C# examples for extraction using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - extraction

> **Extraction** in PDF using C# / .NET -- **355** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **extraction** category.
This folder contains standalone C# examples for extraction operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **extraction**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (353/355 files) ← category-specific
- `using Aspose.Pdf.Text;` (175/355 files)
- `using Aspose.Pdf.Forms;` (70/355 files)
- `using Aspose.Pdf.Annotations;` (55/355 files)
- `using Aspose.Pdf.Tagged;` (20/355 files)
- `using Aspose.Pdf.LogicalStructure;` (19/355 files)
- `using Aspose.Pdf.Vector;` (15/355 files)
- `using Aspose.Pdf.Operators;` (10/355 files)
- `using Aspose.Pdf.Devices;` (8/355 files)
- `using System;` (355/355 files)
- `using System.IO;` (355/355 files)
- `using System.Text.Json;` (69/355 files)
- `using System.Collections.Generic;` (68/355 files)
- `using System.Text;` (46/355 files)
- `using System.Linq;` (42/355 files)
- `using System.Drawing.Imaging;` (16/355 files)
- `using System.Xml.Linq;` (13/355 files)
- `using System.Drawing;` (4/355 files)
- `using System.Drawing.Text;` (1/355 files)
- `using System.IO.Compression;` (1/355 files)
- `using System.Reflection;` (1/355 files)
- `using System.Text.RegularExpressions;` (1/355 files)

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
| [adjust-font-size-page-text](./adjust-font-size-page-text.cs) | Adjust Font Size of PDF Text Fragments and Extract Text | `Document`, `Accept`, `TextFragmentAbsorber` | The example loads a PDF, uses a TextFragmentAbsorber to capture text on page 9, reduces each frag... |
| [combine-pdf-tables-into-csv](./combine-pdf-tables-into-csv.cs) | Combine PDF Tables into a Single CSV | `Document`, `TableAbsorber`, `Visit` | Shows how to extract all tables from a PDF using Aspose.Pdf's TableAbsorber and write them sequen... |
| [convert-pdf-pages-to-high-resolution-png__v2](./convert-pdf-pages-to-high-resolution-png__v2.cs) | Render PDF Page to High-Resolution PNG | `Document`, `Page`, `PageInfo` | Demonstrates loading a PDF with Aspose.Pdf, converting a page to a bitmap at 300 DPI, and saving ... |
| [count-and-extract-images-from-first-pdf-page](./count-and-extract-images-from-first-pdf-page.cs) | Count and Extract Images from First PDF Page | `Document`, `Pages`, `Page` | Shows how to load a PDF with Aspose.Pdf, count the images on the first page, write the count to a... |
| [count-detected-tables-in-pdf](./count-detected-tables-in-pdf.cs) | Count Detected Tables In Pdf | `TableAbsorber` | Count Detected Tables In Pdf |
| [count-extracted-images-from-pdf](./count-extracted-images-from-pdf.cs) | Count Extracted Images from PDF | `Document`, `Page`, `Resources` | Loads a PDF with Aspose.Pdf, iterates through each page to count embedded images, and writes the ... |
| [count-fonts-in-pdf](./count-fonts-in-pdf.cs) | Count Fonts In Pdf |  | Count Fonts In Pdf |
| [count-graphic-elements-on-pdf-page](./count-graphic-elements-on-pdf-page.cs) | Count Graphic Elements on a PDF Page | `Document`, `GraphicsAbsorber`, `Visit` | Shows how to use GraphicsAbsorber to count the graphic objects on a specific PDF page and write t... |
| [count-pdf-form-fields-and-submit-actions](./count-pdf-form-fields-and-submit-actions.cs) | Count Form Fields and Submit Actions in PDF | `Document`, `Page`, `Annotation` | Shows how to load a PDF with Aspose.Pdf, count the total number of form fields, and count SubmitF... |
| [count-pdf-operator-occurrences](./count-pdf-operator-occurrences.cs) | Count PDF Low-Level Operators and Export Summary | `Document`, `Page`, `Operator` | The example loads a PDF with Aspose.Pdf, iterates through each page's low‑level operators, counts... |
| [count-pdf-operators-per-page](./count-pdf-operators-per-page.cs) | Count PDF Page Operators and Export to CSV | `Document`, `Page`, `PageCollection` | Loads a PDF using Aspose.Pdf, counts the low‑level PDF operators on each page, and writes the pag... |
| [count-pdf-page-graphic-elements-csv](./count-pdf-page-graphic-elements-csv.cs) | Count PDF Page Graphic Elements and Export to CSV | `Document`, `Page`, `GraphicsAbsorber` | The example uses Aspose.Pdf's GraphicsAbsorber to visit the first three pages of a PDF, counts th... |
| [count-table-rows-in-pdf](./count-table-rows-in-pdf.cs) | Count Table Rows in PDF and Save to Text File | `Document`, `Page`, `TableAbsorber` | Loads a PDF, extracts tables using TableAbsorber, counts the rows in each table, and writes the r... |
| [count-tables-in-pdf__v2](./count-tables-in-pdf__v2.cs) | Count Tables in a Tagged PDF and Save to Text File | `Document`, `ITaggedContent`, `StructureElement` | Loads a PDF, verifies it is a tagged document, extracts all TableElement objects from the structu... |
| [count-tables-in-tagged-pdf](./count-tables-in-tagged-pdf.cs) | Count Tables in a Tagged PDF and Save to Text File | `Document`, `ITaggedContent`, `StructureElement` | The example opens a PDF, checks if it is tagged, traverses the logical structure to find all Tabl... |
| [count-tables-per-pdf-page](./count-tables-per-pdf-page.cs) | Count Tables per PDF Page | `Document`, `Page`, `TableAbsorber` | Shows how to load a PDF with Aspose.Pdf, use TableAbsorber to detect tables on each page, and out... |
| [count-tables-per-pdf-page__v2](./count-tables-per-pdf-page__v2.cs) | Count Tables on Each PDF Page | `Document`, `Page`, `TableAbsorber` | Shows how to open a PDF with Aspose.Pdf, iterate through its pages, use TableAbsorber to detect t... |
| [count-textfragment-on-page-two](./count-textfragment-on-page-two.cs) | Count Textfragment On Page Two |  | Count Textfragment On Page Two |
| [count-total-cells-in-pdf-tables](./count-total-cells-in-pdf-tables.cs) | Count Total Cells in PDF Tables | `Document`, `ITaggedContent`, `StructureElement` | Demonstrates how to traverse a tagged PDF's structure tree with Aspose.Pdf to locate all table el... |
| [delete-images-extract-text-pdf](./delete-images-extract-text-pdf.cs) | Delete Specific Images from a PDF Page and Extract Text | `Document`, `Page`, `XImageCollection` | The example loads a PDF, removes images at indexes 2 and 4 from page 7, extracts all document tex... |
| [detect-tables-in-pdf](./detect-tables-in-pdf.cs) | Detect Tables in PDF Pages with TableAbsorber | `Document`, `Page`, `TableAbsorber` | Shows how to use Aspose.Pdf's TableAbsorber to detect tables on each page of a PDF and report the... |
| [export-empty-pdf-form-fields-to-text](./export-empty-pdf-form-fields-to-text.cs) | Export Empty PDF Form Fields to Text File | `Document`, `Field`, `Form` | Loads a PDF, scans all form fields, collects those whose Value is empty or null, and writes the f... |
| [export-first-table-to-csv](./export-first-table-to-csv.cs) | Export First PDF Table to CSV | `Document`, `TableAbsorber`, `Visit` | Shows how to extract the first table from a PDF using Aspose.Pdf's TableAbsorber and write its co... |
| [export-graphic-state-matrices](./export-graphic-state-matrices.cs) | Export Graphic State Matrices from PDF | `Document`, `Page`, `OperatorCollection` | Demonstrates how to walk through low‑level PDF operators with Aspose.Pdf, locate the 'cm' (concat... |
| [export-installed-font-names-to-csv](./export-installed-font-names-to-csv.cs) | Export Installed System Fonts to CSV | `InstalledFontCollection` | Retrieves all installed system font families, joins their names into a comma‑separated string, an... |
| [export-last-pdf-table-to-csv](./export-last-pdf-table-to-csv.cs) | Export Last Pdf Table To Csv | `TableAbsorber` | Export Last Pdf Table To Csv |
| [export-pdf-form-field-to-json](./export-pdf-form-field-to-json.cs) | Export PDF Form Field Value to JSON via FileStream | `Document`, `TextBoxField`, `Rectangle` | Demonstrates loading a PDF with Aspose.Pdf using a FileStream, reading a specific form field valu... |
| [export-pdf-form-field-to-json__v2](./export-pdf-form-field-to-json__v2.cs) | Export PDF Form Field Value to JSON via MemoryStream | `Document`, `Form`, `TextBoxField` | Loads a PDF, retrieves a specific text box form field, and serializes its name and value to JSON ... |
| [export-pdf-form-fields-to-compact-json](./export-pdf-form-fields-to-compact-json.cs) | Export PDF Form Fields to Compact JSON | `Document`, `Form`, `ExportToJson` | Demonstrates how to load a PDF document with Aspose.Pdf and export all its form fields to a compa... |
| [export-pdf-form-fields-to-csv__v3](./export-pdf-form-fields-to-csv__v3.cs) | Export PDF Form Fields to CSV | `Document`, `Field`, `TextBoxField` | Loads a PDF, iterates through all form fields, extracts each field's name and value, and writes t... |
| ... | | | *and 325 more files* |

## Category Statistics
- Total examples: 355

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for extraction patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-21 | Run: `20261221_213532_db1233`
<!-- AUTOGENERATED:END -->
