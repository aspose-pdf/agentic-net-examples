---
name: portfolios
description: C# examples for portfolios using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - portfolios

> **Portfolios** in PDF using C# / .NET -- **30** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **portfolios** category.
This folder contains standalone C# examples for portfolios operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **portfolios**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (30/30 files) ← category-specific
- `using System;` (30/30 files)
- `using System.IO;` (30/30 files)
- `using System.Collections.Generic;` (2/30 files)
- `using System.Security.Cryptography;` (1/30 files)
- `using System.Text;` (1/30 files)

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
| [add-excel-file-to-pdf-portfolio](./add-excel-file-to-pdf-portfolio.cs) | Add Excel File to PDF Portfolio | `Document`, `Collection`, `FileSpecification` | Shows how to embed an Excel file into a PDF portfolio, set a custom description, and save the por... |
| [add-file-to-pdf-portfolio-extract-description](./add-file-to-pdf-portfolio-extract-description.cs) | Add File to PDF Portfolio and Extract Its Description | `Document`, `Collection`, `FileSpecification` | Demonstrates how to embed a file into a PDF portfolio using Aspose.Pdf, assign a description, and... |
| [add-text-file-to-pdf-portfolio](./add-text-file-to-pdf-portfolio.cs) | Add Text File to PDF Portfolio with Description | `Document`, `Collection`, `FileSpecification` | Demonstrates how to create a PDF portfolio, embed a text file into it, set a custom description f... |
| [add-word-document-to-pdf-portfolio__v2](./add-word-document-to-pdf-portfolio__v2.cs) | Add Word Document to PDF Portfolio with Description | `Document`, `Collection`, `FileSpecification` | Shows how to create a new PDF Portfolio, attach a Word file as a portfolio entry, set its descrip... |
| [count-embedded-files-in-pdf](./count-embedded-files-in-pdf.cs) | Count Embedded Files in PDF | `Document`, `EmbeddedFiles`, `EmbeddedFileCollection` | Shows how to retrieve the EmbeddedFileCollection from a PDF using Aspose.Pdf, count the embedded ... |
| [create-extract-pdf-portfolio](./create-extract-pdf-portfolio.cs) | Create and Extract PDF Portfolio (Embedded Files) | `Document`, `Collection`, `FileSpecification` | Demonstrates how to embed multiple files into a PDF portfolio using Aspose.Pdf, save the document... |
| [create-pdf-portfolio-embed-extract](./create-pdf-portfolio-embed-extract.cs) | Create PDF Portfolio, Embed File with Empty Description, and... | `Document`, `Collection`, `FileSpecification` | Demonstrates how to create a PDF portfolio, add an embedded file with an empty description, save ... |
| [create-pdf-portfolio-extract-embedded-pdfs](./create-pdf-portfolio-extract-embedded-pdfs.cs) | Create PDF Portfolio and Extract Embedded PDFs | `Document`, `Collection`, `FileSpecification` | Demonstrates how to build a PDF portfolio by embedding multiple files with Aspose.Pdf and then ex... |
| [create-pdf-portfolio-multiple-files](./create-pdf-portfolio-multiple-files.cs) | Create PDF Portfolio with Multiple File Types | `Document`, `Collection`, `FileSpecification` | Demonstrates how to build a PDF portfolio, embed different file types (Word, Excel, image) with d... |
| [create-pdf-portfolio-unicode-image](./create-pdf-portfolio-unicode-image.cs) | Create PDF Portfolio with Unicode Image | `Document`, `Collection`, `FileSpecification` | Shows how to create a PDF portfolio, embed an image file whose name contains non‑ASCII characters... |
| [create-pdf-portfolio-with-attachments__v2](./create-pdf-portfolio-with-attachments__v2.cs) | Create PDF Portfolio with File Attachments | `Document`, `Collection`, `FileSpecification` | Demonstrates how to build a PDF portfolio using Aspose.Pdf, attach multiple files with descriptio... |
| [create-pdf-portfolio-with-embedded-file](./create-pdf-portfolio-with-embedded-file.cs) | Create PDF Portfolio with Embedded File and Unicode Name | `Document`, `FileSpecification`, `EmbeddedFilesCollection` | Demonstrates how to create a PDF portfolio, embed a file with a description and a Unicode display... |
| [create-pdf-portfolio-with-embedded-files](./create-pdf-portfolio-with-embedded-files.cs) | Create PDF Portfolio with Embedded Files and Descriptions | `Document`, `Collection`, `FileSpecification` | Demonstrates how to build a PDF portfolio, embed multiple files with distinct descriptions, and s... |
| [create-pdf-portfolio-with-long-description](./create-pdf-portfolio-with-long-description.cs) | Create PDF Portfolio with Long Description and Extract Files | `Document`, `Collection`, `FileSpecification` | Demonstrates how to build a PDF portfolio, embed a file with a multi‑line description, and then e... |
| [create-pdf-portfolio-with-unicode-filename](./create-pdf-portfolio-with-unicode-filename.cs) | Create PDF Portfolio with Unicode File Name and Extract File... | `Document`, `Collection`, `FileSpecification` | Demonstrates how to embed a file whose name contains Unicode characters (emoji) into a PDF portfo... |
| [delete-all-embedded-files-from-pdf-portfolio](./delete-all-embedded-files-from-pdf-portfolio.cs) | Delete All Embedded Files from PDF Portfolio | `Document`, `EmbeddedFiles`, `Delete` | Shows how to remove every embedded file from a PDF portfolio using the EmbeddedFiles collection a... |
| [extract-embedded-file-names-from-pdf-portfolio](./extract-embedded-file-names-from-pdf-portfolio.cs) | Extract Embedded File Names from PDF Portfolio | `Document`, `EmbeddedFiles`, `EmbeddedFilesCollection` | Loads a PDF portfolio, enumerates its embedded files, and writes each file name to a text file. |
| [extract-embedded-file-names-from-pdf-portfolio__v2](./extract-embedded-file-names-from-pdf-portfolio__v2.cs) | Extract Embedded File Names from PDF Portfolio | `Document`, `FileSpecification`, `EmbeddedFiles` | Loads a PDF portfolio, reads the Name property of each embedded file, and writes the list of file... |
| [extract-embedded-file-names-from-pdf-portfolio__v3](./extract-embedded-file-names-from-pdf-portfolio__v3.cs) | Extract Embedded File Names from PDF Portfolio | `Document`, `ctor(string)`, `EmbeddedFilesCollection` | Demonstrates how to read attachment filenames from a PDF Portfolio using Aspose.Pdf and write the... |
| [extract-embedded-file-names](./extract-embedded-file-names.cs) | Extract Embedded File Names from PDF | `Document`, `EmbeddedFileCollection`, `FileSpecification` | Demonstrates how to iterate over a PDF's EmbeddedFileCollection using Aspose.Pdf, retrieve each e... |
| [extract-embedded-files-from-pdf-portfolio__v3](./extract-embedded-files-from-pdf-portfolio__v3.cs) | Extract Embedded Files from PDF Portfolio | `Document`, `DocumentInfo`, `EmbeddedFilesCollection` | Shows how to load a PDF portfolio using Aspose.Pdf, iterate its EmbeddedFiles collection, and sav... |
| [extract-embedded-files-from-pdf-portfolio__v4](./extract-embedded-files-from-pdf-portfolio__v4.cs) | Extract Embedded Files from PDF Portfolio | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates how to load a PDF portfolio using Aspose.Pdf, enumerate its embedded files, and save... |
| [extract-embedded-files-from-pdf-portfolio__v5](./extract-embedded-files-from-pdf-portfolio__v5.cs) | Extract Embedded Files from PDF Portfolio Using Unicode Name... | `Document`, `FileSpecification`, `EmbeddedFiles` | Loads a PDF portfolio, iterates through its embedded FileSpecification objects, and saves each at... |
| [extract-embedded-files-from-pdf](./extract-embedded-files-from-pdf.cs) | Extract Embedded Files from PDF | `Document`, `EmbeddedFiles`, `EmbeddedFileCollection` | Shows how to load a PDF with Aspose.Pdf, enumerate its embedded files collection, and write each ... |
| [extract-embedded-files-hash-pdf-portfolio](./extract-embedded-files-hash-pdf-portfolio.cs) | Extract Embedded Files from PDF Portfolio and Compute SHA256... | `Document`, `EmbeddedFiles`, `FileSpecification` | Loads a PDF portfolio, extracts each embedded file, computes its SHA256 hash, and writes the file... |
| [extract-unicode-names-from-pdf-portfolio](./extract-unicode-names-from-pdf-portfolio.cs) | Extract Unicode Names of Embedded Files from PDF Portfolio | `Document`, `FileSpecification`, `EmbeddedFiles` | Loads a PDF portfolio, enumerates its embedded files and writes each file's UnicodeName (or fallb... |
| [generate-csv-report-embedded-files](./generate-csv-report-embedded-files.cs) | Generate CSV Report of Embedded Files in a PDF | `Document`, `FileSpecification`, `EmbeddedFiles` | The example loads a PDF, iterates through its embedded file collection, extracts each file's name... |
| [list-embedded-file-names-from-pdf-portfolio](./list-embedded-file-names-from-pdf-portfolio.cs) | List Embedded File Names from PDF Portfolio | `Document`, `FileSpecification`, `EmbeddedFilesCollection` | Demonstrates how to open a PDF portfolio, enumerate its embedded files, and write each file's nam... |
| [list-embedded-file-names-in-pdf-portfolio](./list-embedded-file-names-in-pdf-portfolio.cs) | List Embedded File Names in PDF Portfolio | `Document`, `FileSpecification`, `EmbeddedFiles` | Loads a PDF portfolio, enumerates each embedded file, and writes both its UnicodeName and Name to... |
| [pdf-portfolio-embedded-file-sizes-report](./pdf-portfolio-embedded-file-sizes-report.cs) | Generate Report of Embedded File Sizes in a PDF Portfolio | `Document`, `FileSpecificationCollection`, `FileSpecification` | Loads a PDF portfolio, enumerates its embedded files, and writes each file's size in bytes to a t... |

## Category Statistics
- Total examples: 30

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for portfolios patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-06 | Run: `20261206_212032_1b8a7f`
<!-- AUTOGENERATED:END -->
