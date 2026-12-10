---
name: files
description: C# examples for files using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - files

> **Files** in PDF using C# / .NET -- **133** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **files** category.
This folder contains standalone C# examples for files operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **files**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (133/133 files) ← category-specific
- `using Aspose.Pdf.Text;` (119/133 files) ← category-specific
- `using System;` (133/133 files)
- `using System.IO;` (126/133 files)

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
| [add-alpha-beta-gamma-pages-to-pdf](./add-alpha-beta-gamma-pages-to-pdf.cs) | Add Alpha, Beta, Gamma Pages to PDF | `Document`, `Page`, `TextFragment` | Demonstrates opening an existing PDF, adding three new pages, inserting the text "Alpha", "Beta",... |
| [add-alpha-beta-gamma-pages-to-pdf__v2](./add-alpha-beta-gamma-pages-to-pdf__v2.cs) | Add Alpha, Beta, Gamma Pages to PDF | `Document`, `Page`, `TextFragment` | Demonstrates how to open an existing PDF, add three new pages, insert specific text on each page,... |
| [add-blank-page-to-pdf__v2](./add-blank-page-to-pdf__v2.cs) | Add Blank Page to PDF and Save | `Document`, `Pages`, `PageCollection` | Demonstrates loading an existing PDF with Aspose.Pdf, inserting an empty page, and saving the mod... |
| [add-bottom-text-to-last-pdf-page](./add-bottom-text-to-last-pdf-page.cs) | Add Bottom Text to PDF's Last Page | `Document`, `Page`, `TextFragment` | Demonstrates opening a PDF with Aspose.Pdf, locating the last page, creating a TextFragment posit... |
| [add-content-and-page-count-to-pdf](./add-content-and-page-count-to-pdf.cs) | Add Content Page and Page Count to PDF | `Document`, `Page`, `TextFragment` | Demonstrates opening an existing PDF, adding a page with custom text, retrieving the total page c... |
| [add-content-and-page-count-to-pdf__v2](./add-content-and-page-count-to-pdf__v2.cs) | Add Content Page and Page Count to PDF | `Document`, `Page`, `TextFragment` | Demonstrates opening an existing PDF, adding a page with custom text, retrieving the total page c... |
| [add-content-page-and-page-count](./add-content-page-and-page-count.cs) | Add Content Page and Display Page Count in PDF | `Document`, `Page`, `TextFragment` | Demonstrates loading an existing PDF, adding a page with custom text, retrieving the total page c... |
| [add-custom-text-to-new-pdf-page](./add-custom-text-to-new-pdf-page.cs) | Add a Blank Page with Custom Text to PDF | `Document`, `Save`, `Page` | Loads an existing PDF, appends a blank page, inserts a custom text fragment at a specified positi... |
| [add-empty-page-convert-pdf-v1-7](./add-empty-page-convert-pdf-v1-7.cs) | Add Empty Page and Convert PDF to Version 1.7 | `Document`, `Convert`, `Pages` | Loads an existing PDF, converts it to PDF 1.7, appends an empty page, and saves the result using ... |
| [add-empty-page-to-pdf-and-save-by-file-path](./add-empty-page-to-pdf-and-save-by-file-path.cs) | Add Empty Page to PDF and Save by File Path | `Document`, `Save`, `Pages` | Loads an existing PDF, appends an empty page at the end, and saves the modified document using th... |
| [add-empty-page-to-pdf-and-save-stream](./add-empty-page-to-pdf-and-save-stream.cs) | Add Empty Page to PDF and Save via Stream | `Document`, `Save`, `Pages` | Loads an existing PDF, inserts a blank page, saves the modified document to a MemoryStream, and w... |
| [add-empty-page-to-pdf-and-save-via-stream](./add-empty-page-to-pdf-and-save-via-stream.cs) | Add Empty Page to PDF and Save via Stream | `Document`, `Add`, `Save` | Demonstrates loading a PDF with Aspose.Pdf, adding an empty page, saving the document to a Memory... |
| [add-empty-page-to-pdf-save-stream](./add-empty-page-to-pdf-save-stream.cs) | Add Empty Page to PDF and Save via Stream | `Document`, `Save`, `Pages` | Demonstrates loading a PDF with Aspose.Pdf, adding a blank page, and saving the modified document... |
| [add-empty-page-to-pdf](./add-empty-page-to-pdf.cs) | Add Empty Page to PDF | `Document`, `Pages`, `Add` | Loads an existing PDF file, appends an empty page at the end, and saves the modified document to ... |
| [add-empty-page-to-pdf__v2](./add-empty-page-to-pdf__v2.cs) | Add Empty Page to PDF and Save via Stream | `Document`, `Pages`, `Add` | Demonstrates loading an existing PDF with Aspose.Pdf, appending an empty page, and saving the res... |
| [add-empty-page-to-pdf__v3](./add-empty-page-to-pdf__v3.cs) | Add Empty Page to PDF and Save | `Document`, `Pages`, `Add` | Demonstrates loading an existing PDF, appending a blank page, and saving the result using the sim... |
| [add-empty-page-to-pdf__v4](./add-empty-page-to-pdf__v4.cs) | Add Empty Page to PDF and Save | `Document`, `Pages`, `Add` | Shows how to load an existing PDF with Aspose.Pdf, append an empty page, and save the modified do... |
| [add-empty-page-to-pdf__v5](./add-empty-page-to-pdf__v5.cs) | Add Empty Page to PDF and Save | `Document`, `Pages`, `Add` | Demonstrates loading an existing PDF, appending a blank page, and saving the result to a new file... |
| [add-empty-pages-to-pdf-saveoptions](./add-empty-pages-to-pdf-saveoptions.cs) | Add Empty Pages to PDF Using SaveOptions | `Document`, `PageCollection`, `Add` | The example loads an existing PDF, appends two blank pages, and saves the modified document using... |
| [add-empty-pages-to-pdf](./add-empty-pages-to-pdf.cs) | Add Empty Pages to PDF Document | `Document`, `Pages`, `Add` | Demonstrates loading an existing PDF with Aspose.Pdf, appending two blank pages, and saving the m... |
| [add-empty-pages-to-pdf__v2](./add-empty-pages-to-pdf__v2.cs) | Add Empty Pages to PDF Document | `Document`, `Pages`, `Add` | Shows how to load an existing PDF with Aspose.Pdf, insert three blank pages, and save the modifie... |
| [add-extra-page-to-pdf](./add-extra-page-to-pdf.cs) | Add Extra Page with Text to PDF | `Document`, `Save`, `Add` | Demonstrates loading an existing PDF, appending a new blank page, inserting the text "Extra", and... |
| [add-extra-pages-and-text-to-pdf](./add-extra-pages-and-text-to-pdf.cs) | Add Extra Pages and Text to PDF | `Document`, `Page`, `TextFragment` | Demonstrates how to open an existing PDF, append new pages, place a text fragment on the first ad... |
| [add-extra-pages-with-text](./add-extra-pages-with-text.cs) | Add Extra Pages with Text to PDF | `Document`, `Page`, `TextFragment` | Shows how to load an existing PDF, add two new pages, place a TextFragment on each page, and save... |
| [add-footer-to-pdf-page](./add-footer-to-pdf-page.cs) | Add Footer to a New PDF Page | `Document`, `Page`, `TextFragment` | Demonstrates loading an existing PDF, adding a blank page, placing a footer text fragment at the ... |
| [add-header-and-footer-to-pdf](./add-header-and-footer-to-pdf.cs) | Add Header and Footer to PDF | `Document`, `Page`, `TextFragment` | Shows how to insert a header on the first page and a footer on the last page of a PDF document us... |
| [add-header-and-page-count-to-pdf](./add-header-and-page-count-to-pdf.cs) | Add Header and Page Count to PDF | `Document`, `Page`, `TextFragment` | Shows how to load an existing PDF, add a page with a header, retrieve the total page count, add a... |
| [add-header-footer-pages-to-pdf](./add-header-footer-pages-to-pdf.cs) | Add Header and Footer Pages to PDF | `Document`, `Page`, `TextFragment` | Demonstrates opening an existing PDF, adding two new pages, inserting a "Header" and a "Footer" t... |
| [add-header-footer-pages-to-pdf__v2](./add-header-footer-pages-to-pdf__v2.cs) | Add Header and Footer Pages to PDF | `Document`, `Page`, `TextFragment` | Demonstrates opening an existing PDF, adding separate pages for a header and a footer using TextF... |
| [add-header-footer-pages-to-pdf__v3](./add-header-footer-pages-to-pdf__v3.cs) | Add Header and Footer Pages to PDF | `Document`, `Page`, `TextFragment` | Demonstrates how to open an existing PDF, add two new pages, insert a header on the first added p... |
| ... | | | *and 103 more files* |

## Category Statistics
- Total examples: 133

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for files patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-02 | Run: `20261202_082031_e03af1`
<!-- AUTOGENERATED:END -->
