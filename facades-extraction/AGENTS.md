---
name: facades-extraction
description: C# examples for facades-extraction using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-extraction

> **Facades extraction** in PDF using C# / .NET -- **122** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-extraction** category.
This folder contains standalone C# examples for facades-extraction operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-extraction**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (104/122 files) ← category-specific
- `using Aspose.Pdf;` (28/122 files)
- `using Aspose.Pdf.Annotations;` (10/122 files)
- `using Aspose.Pdf.Text;` (1/122 files)
- `using System;` (122/122 files)
- `using System.IO;` (122/122 files)
- `using System.Drawing.Imaging;` (14/122 files)
- `using System.Text;` (13/122 files)
- `using System.Collections.Generic;` (6/122 files)
- `using System.Drawing;` (1/122 files)
- `using System.Linq;` (1/122 files)
- `using System.Text.Json;` (1/122 files)

## Common Code Pattern

Most files in this category use `PdfExtractor` from `Aspose.Pdf.Facades`:

```csharp
PdfExtractor tool = new PdfExtractor();
tool.BindPdf("input.pdf");
// ... PdfExtractor operations ...
tool.Save("output.pdf");
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [count-pdf-annotations](./count-pdf-annotations.cs) | Count PDF Annotations and Write to Text File | `Document`, `Page`, `PageCollection` | Loads a PDF, iterates through its pages to count all annotations, and writes the total count to a... |
| [detect-images-in-pdf-to-json](./detect-images-in-pdf-to-json.cs) | Detect Images in PDF Using PdfExtractor | `PdfExtractor`, `BindPdf`, `ExtractImage` | Loads a PDF, uses Aspose.Pdf's PdfExtractor to check whether the document contains any images, an... |
| [detect-pdf-images-and-write-presence](./detect-pdf-images-and-write-presence.cs) | Detect Images in PDF and Write Presence Result | `PdfExtractor`, `BindPdf`, `ExtractImage` | Loads a PDF, uses Aspose.Pdf.Facades.PdfExtractor to check if any images are present, and writes ... |
| [detect-pdf-images-and-write-result](./detect-pdf-images-and-write-result.cs) | Detect Images in PDF and Write Result to File | `PdfExtractor`, `BindPdf`, `ExtractImage` | Loads a PDF with Aspose.Pdf.Facades.PdfExtractor, extracts images, checks for any image using Has... |
| [detect-text-and-images-in-pdf-to-csv](./detect-text-and-images-in-pdf-to-csv.cs) | Detect Text and Images in PDF and Export Results to CSV | `Document`, `Page`, `TextFragment` | Loads a PDF, checks each page for the presence of text fragments and images, and writes the resul... |
| [export-pdf-form-data-to-fdf__v3](./export-pdf-form-data-to-fdf__v3.cs) | Export PDF Form Data to FDF using Aspose.Pdf.Facades.Form | `Form`, `BindPdf`, `ExportFdf` | Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the... |
| [export-pdf-form-data-to-fdf__v4](./export-pdf-form-data-to-fdf__v4.cs) | Export PDF Form to FDF using Aspose.Pdf.Facades | `Form`, `BindPdf`, `ExportFdf` | Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the... |
| [export-pdf-form-data-to-fdf__v5](./export-pdf-form-data-to-fdf__v5.cs) | Export PDF Form Data to FDF using Aspose.Pdf.Facades.Form | `Form`, `BindPdf`, `ExportFdf` | Demonstrates how to bind a PDF containing form fields with the Aspose.Pdf.Facades.Form class and ... |
| [export-pdf-form-data-to-fdf__v6](./export-pdf-form-data-to-fdf__v6.cs) | Export PDF Form Data to FDF using Aspose.Pdf.Facades.Form | `Form`, `BindPdf`, `ExportFdf` | Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the... |
| [export-pdf-form-data-to-fdf__v7](./export-pdf-form-data-to-fdf__v7.cs) | Export PDF Form Data to FDF using Aspose.Pdf.Facades.Form | `Form`, `BindPdf`, `ExportFdf` | Demonstrates how to bind an interactive PDF form and export its data to an FDF file using the Asp... |
| [export-pdf-form-data-to-fdf__v8](./export-pdf-form-data-to-fdf__v8.cs) | Export PDF Form Data to FDF using Aspose.Pdf.Facades.Form | `Form`, `BindPdf`, `ExportFdf` | Demonstrates how to bind a PDF containing interactive form fields and export its data to an FDF f... |
| [export-pdf-form-data-to-xfdf](./export-pdf-form-data-to-xfdf.cs) | Export PDF Form Data to XFDF using Aspose.Pdf.Facades.Form | `Form`, `BindPdf`, `ExportXfdf` | Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the... |
| [export-pdf-form-data-to-xfdf__v2](./export-pdf-form-data-to-xfdf__v2.cs) | Export PDF Form Data to XFDF using Aspose.Pdf.Facades.Form | `Form`, `BindPdf`, `ExportXfdf` | Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the... |
| [export-pdf-form-data-to-xfdf__v3](./export-pdf-form-data-to-xfdf__v3.cs) | Export PDF Form Data to XFDF | `Form`, `BindPdf`, `ExportXfdf` | Demonstrates how to bind a PDF containing form fields using the Form facade and export the form d... |
| [export-pdf-form-data-to-xfdf__v4](./export-pdf-form-data-to-xfdf__v4.cs) | Export PDF Form Data to XFDF | `Form`, `BindPdf`, `ExportXfdf` | Demonstrates how to load a PDF containing form fields with Aspose.Pdf.Facades.Form, bind the docu... |
| [export-pdf-form-data-to-xfdf__v5](./export-pdf-form-data-to-xfdf__v5.cs) | Export PDF Form Data to XFDF | `Form`, `BindPdf`, `ExportXfdf` | Demonstrates how to bind a PDF containing form fields using Aspose.Pdf.Facades.Form and export th... |
| [export-pdf-form-data-to-xfdf__v6](./export-pdf-form-data-to-xfdf__v6.cs) | Export PDF Form Data to XFDF | `Form`, `BindPdf`, `ExportXfdf` | Demonstrates how to bind a PDF containing form fields using Aspose.Pdf.Facades.Form and export th... |
| [export-pdf-form-data-to-xfdf__v7](./export-pdf-form-data-to-xfdf__v7.cs) | Export PDF Form to XFDF using Aspose.Pdf.Facades.Form | `Form`, `BindPdf`, `ExportXfdf` | Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the... |
| [export-pdf-form-data-to-xml__v10](./export-pdf-form-data-to-xml__v10.cs) | Export PDF Form Data to XML using Aspose.Pdf.Facades.Form | `Form`, `BindPdf`, `ExportXml` | Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the... |
| [export-pdf-form-data-to-xml__v11](./export-pdf-form-data-to-xml__v11.cs) | Export PDF Form Data to XML | `Form`, `BindPdf`, `ExportXml` | Demonstrates how to bind a PDF containing form fields using Aspose.Pdf.Facades.Form and export th... |
| [export-pdf-form-data-to-xml__v12](./export-pdf-form-data-to-xml__v12.cs) | Export PDF Form Data to XML using Aspose.Pdf Form Facade | `Form`, `BindPdf`, `ExportXml` | Demonstrates how to bind a PDF containing AcroForm fields with Aspose.Pdf.Facades.Form and export... |
| [export-pdf-form-data-to-xml__v13](./export-pdf-form-data-to-xml__v13.cs) | Export PDF Form Data to XML | `Form`, `BindPdf`, `ExportXml` | Shows how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the form d... |
| [export-pdf-form-data-to-xml__v8](./export-pdf-form-data-to-xml__v8.cs) | Export PDF Form Fields to XML | `Form`, `BindPdf`, `ExportXml` | Demonstrates how to bind a PDF containing form fields using Aspose.Pdf.Facades.Form and export th... |
| [export-pdf-form-data-to-xml__v9](./export-pdf-form-data-to-xml__v9.cs) | Export PDF Form Data to XML | `Form`, `BindPdf`, `ExportXml` | Shows how to bind a PDF that contains an interactive form and export the form fields to an XML fi... |
| [export-pdf-form-fields-to-fdf__v7](./export-pdf-form-fields-to-fdf__v7.cs) | Export PDF Form Data to FDF | `Form`, `BindPdf`, `ExportFdf` | Shows how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the form d... |
| [export-pdf-form-fields-to-xfdf__v10](./export-pdf-form-fields-to-xfdf__v10.cs) | Export PDF Form to XFDF using Aspose.Pdf.Facades.Form | `Form`, `BindPdf`, `ExportXfdf` | Demonstrates loading a PDF with form fields via Aspose.Pdf.Facades.Form and exporting the form da... |
| [export-pdf-form-fields-to-xml__v11](./export-pdf-form-fields-to-xml__v11.cs) | Export PDF Form Data to XML using Aspose.Pdf.Facades.Form | `Form`, `BindPdf`, `ExportXml` | Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the... |
| [export-pdf-form-to-fdf__v2](./export-pdf-form-to-fdf__v2.cs) | Export PDF Form Data to FDF using Aspose.Pdf.Facades | `Form`, `BindPdf`, `ExportFdf` | Shows how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the collec... |
| [extract-all-annotation-types](./extract-all-annotation-types.cs) | Extract All Annotation Types from PDF | `Document`, `Page`, `Annotation` | Shows how to enumerate every annotation in a PDF, identify its type, optionally read its contents... |
| [extract-annotation-text-from-pdf-pages](./extract-annotation-text-from-pdf-pages.cs) | Extract Annotations from Specific PDF Pages | `Document`, `Page`, `PageCollection` | Shows how to load a PDF with Aspose.Pdf, iterate pages 10‑15, read each annotation's Contents, an... |
| ... | | | *and 92 more files* |

## Category Statistics
- Total examples: 122

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-extraction patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-31 | Run: `20261231_053747_795eba`
<!-- AUTOGENERATED:END -->
