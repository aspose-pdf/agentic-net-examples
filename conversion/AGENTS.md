---
name: conversion
description: C# examples for conversion using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - conversion

> **Conversion** in PDF using C# / .NET -- **595** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **conversion** category.
This folder contains standalone C# examples for conversion operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **conversion**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (594/595 files) ← category-specific
- `using Aspose.Pdf.Devices;` (104/595 files)
- `using Aspose.Pdf.Text;` (87/595 files)
- `using Aspose.Pdf.Drawing;` (11/595 files)
- `using Aspose.Pdf.Annotations;` (6/595 files)
- `using Aspose.Pdf.Tagged;` (4/595 files)
- `using Aspose.Pdf.Facades;` (2/595 files)
- `using Aspose.Pdf.LogicalStructure;` (2/595 files)
- `using Aspose.Pdf.Forms;` (1/595 files)
- `using Aspose.Pdf.Security;` (1/595 files)
- `using System;` (595/595 files)
- `using System.IO;` (594/595 files)
- `using System.Text;` (14/595 files)
- `using System.Xml;` (12/595 files)
- `using System.Xml.Linq;` (10/595 files)
- `using System.IO.Compression;` (5/595 files)
- `using System.Linq;` (4/595 files)
- `using System.Drawing;` (3/595 files)
- `using System.Xml.Xsl;` (3/595 files)
- `using System.Collections.Generic;` (2/595 files)
- `using System.Diagnostics;` (2/595 files)
- `using System.Drawing.Imaging;` (2/595 files)
- `using System.Reflection;` (2/595 files)
- `using System.Text.RegularExpressions;` (2/595 files)
- `using System.Security.Cryptography;` (1/595 files)
- `using System.Text.Json;` (1/595 files)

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
| [add-cell-to-table-from-xml](./add-cell-to-table-from-xml.cs) | Add Cell to Table in PDF from XML | `Document`, `Table`, `Row` | Loads a PDF structure from an XML file, inserts a new cell with specific text into an existing ta... |
| [add-circle-to-graph-from-xml](./add-circle-to-graph-from-xml.cs) | Add Circle Shape to PDF from XML | `Document`, `XmlLoadOptions`, `Page` | Loads a PDF document from an XML representation, finds or creates a Graph on the first page, adds... |
| [add-external-text-file-attachment-to-pdfa3b](./add-external-text-file-attachment-to-pdfa3b.cs) | Add External Text File Attachment to PDF/A‑3b Document | `Document`, `FileSpecification`, `Convert` | Demonstrates how to embed an external text file into a PDF, convert the document to PDF/A‑3b comp... |
| [add-external-xml-attachment-to-pdfa](./add-external-xml-attachment-to-pdfa.cs) | Add XML Attachment to PDF/A-1b Document | `Document`, `Convert`, `PDF_A_1B` | Shows how to convert a PDF to PDF/A‑1b format and embed an external XML file as an attachment usi... |
| [add-graph-element-embed-xml-into-pdf](./add-graph-element-embed-xml-into-pdf.cs) | Add Graph Element to XML Before Generating PDF | `Document`, `Save` | Shows how to programmatically insert a <Graph> element containing a Circle and GraphInfo into an ... |
| [add-html-cdata-fragment-to-xml-for-pdf-binding](./add-html-cdata-fragment-to-xml-for-pdf-binding.cs) | Add HtmlFragment CDATA to PDF via XML Binding | `Document`, `XmlSaveOptions`, `BindXml` | Demonstrates exporting a PDF to XML, inserting an <HtmlFragment> element with CDATA HTML, and bin... |
| [add-html-fragment-to-pdf](./add-html-fragment-to-pdf.cs) | Insert HtmlFragment with CDATA into PDF via XML | `Document`, `XmlSaveOptions`, `Save` | Shows how to export a PDF to XML, add an HtmlFragment element containing CDATA‑wrapped HTML, and ... |
| [add-image-background-and-overlay-icon](./add-image-background-and-overlay-icon.cs) | Create PDF with Background and Overlay Image | `Document`, `Page`, `Image` | Demonstrates how to create a new PDF, add a page, place a background TIFF image with a fixed widt... |
| [add-image-path-to-xml-for-pdf-binding](./add-image-path-to-xml-for-pdf-binding.cs) | Add Image to PDF via XML Element and ImageStamp | `Document`, `ImageStamp`, `AddStamp` | Demonstrates how to insert a runtime image path into an XML document and then place that image on... |
| [add-image-reference-via-xml-binding](./add-image-reference-via-xml-binding.cs) | Add Image to PDF Using XML and ImageStamp | `Document`, `XmlSaveOptions`, `ImageStamp` | The example exports a PDF to XML, inserts an <Image> element with a File attribute, saves the mod... |
| [add-image-to-pdf-from-xml](./add-image-to-pdf-from-xml.cs) | Add Image to PDF Loaded from XML | `XmlLoadOptions`, `Document`, `Page` | Loads a PDF represented as an XML file, inserts an image from a file onto the first page, and sav... |
| [add-image-with-fixed-height-to-pdf](./add-image-with-fixed-height-to-pdf.cs) | Add Image with Fixed Height to PDF | `Document`, `Page`, `Image` | Demonstrates creating a PDF, adding a page, embedding an image from a file stream, fixing its hei... |
| [add-logo-to-each-pdf-page](./add-logo-to-each-pdf-page.cs) | Add Same Image to Multiple PDF Pages | `Document`, `Page`, `Image` | Shows how to create a PDF, add four pages, place the same GIF image on each page, and save the re... |
| [add-row-to-table-from-xml-pdf](./add-row-to-table-from-xml-pdf.cs) | Add Table Row to PDF from XML | `Document`, `XmlLoadOptions`, `ITaggedContent` | The example loads an XML file as a PDF document, accesses the tagged structure, creates or finds ... |
| [add-table-with-alignment-to-pdf](./add-table-with-alignment-to-pdf.cs) | Add Custom Aligned Table to PDF via XML Binding | `Document`, `BindXml`, `Save` | Shows how to insert a Table element with a custom Alignment attribute into an XML data file and b... |
| [adjust-pageinfo-margins-and-generate-pdf](./adjust-pageinfo-margins-and-generate-pdf.cs) | Load PDF from XML and Adjust Page Margins | `Document`, `XmlLoadOptions`, `PageInfo` | Demonstrates loading a PDF document from its XML representation, modifying the first page's margi... |
| [attach-file-convert-pdf-to-pdfa-3a](./attach-file-convert-pdf-to-pdfa-3a.cs) | Attach File and Convert PDF to PDF/A‑3a | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates embedding an external file into a PDF, converting the document to PDF/A‑3a complianc... |
| [attach-file-convert-pdf-to-pdfa-3a__v2](./attach-file-convert-pdf-to-pdfa-3a__v2.cs) | Attach File and Convert PDF to PDF/A-3a with Auto‑Tagging | `Document`, `FileSpecification`, `AutoTaggingSettings` | The example demonstrates embedding an external file into a PDF, enabling auto‑tagging, converting... |
| [attach-file-convert-pdf-to-pdfa-3a__v3](./attach-file-convert-pdf-to-pdfa-3a__v3.cs) | Attach File and Convert PDF to PDF/A‑3a with Font Substituti... | `FontRepository`, `SimpleFontSubstitution`, `Document` | Demonstrates attaching a file to a PDF page, configuring a simple font substitution, and converti... |
| [batch-convert-pdf-to-pdfe1-with-validation](./batch-convert-pdf-to-pdfe1-with-validation.cs) | Convert PDFs to PDF/E‑1 and Generate Validation Reports | `Document`, `Convert`, `Save` | Converts all PDF files in a folder to PDF/E‑1 compliance using Aspose.Pdf, saves the converted PD... |
| [batch-convert-pdfs-to-jpeg-custom-naming](./batch-convert-pdfs-to-jpeg-custom-naming.cs) | Batch Convert PDFs to JPEG Images with Custom Naming | `Document`, `JpegDevice`, `Resolution` | Shows how to iterate through PDF files in a folder, render each page to a JPEG image using Aspose... |
| [batch-convert-pdfs-to-multi-page-tiff](./batch-convert-pdfs-to-multi-page-tiff.cs) | Batch Convert PDFs to Multi‑Page TIFF | `Document`, `Add`, `TiffDevice` | Demonstrates how to combine multiple PDF files into a single document and convert it to a multi‑p... |
| [batch-convert-pdfs-to-pdf-e1-with-validation](./batch-convert-pdfs-to-pdf-e1-with-validation.cs) | Batch Convert PDFs to PDF/E-1 with Validation Reports | `Document`, `Convert`, `Save` | Shows how to iterate through a folder of PDF files, convert each to PDF/E‑1 using Aspose.Pdf, and... |
| [batch-convert-pdfs-to-pdfx-1a-2003](./batch-convert-pdfs-to-pdfx-1a-2003.cs) | Batch Convert PDFs to PDF/X-1a:2003 | `Document`, `Convert`, `Save` | Shows how to load all PDF files from a folder, convert each to PDF/X-1a:2003 format without an ex... |
| [batch-convert-pdfs-to-pdfx-1a](./batch-convert-pdfs-to-pdfx-1a.cs) | Batch Convert PDFs to PDF/X-1a Using Aspose.Pdf | `Document`, `PdfFormat`, `ConvertErrorAction` | Demonstrates processing all PDF files in a folder, applying optional font substitution, and conve... |
| [batch-convert-pdfs-to-png](./batch-convert-pdfs-to-png.cs) | Batch Convert PDFs to PNG Images Preserving Folder Structure | `Document`, `PngDevice`, `Resolution` | Demonstrates how to recursively locate PDF files, keep their relative directory hierarchy, and co... |
| [batch-convert-pdfs-to-pptx-slides-as-images](./batch-convert-pdfs-to-pptx-slides-as-images.cs) | Batch Convert PDFs to PPTX with SlidesAsImages | `Document`, `PptxSaveOptions`, `Save` | Shows how to convert all PDF files in a directory to PPTX presentations using Aspose.Pdf, rasteri... |
| [bind-custom-pageinfo-xml-to-pdf](./bind-custom-pageinfo-xml-to-pdf.cs) | Create PDF with Custom PageInfo via XML Binding | `Document`, `Page`, `TextBoxField` | Demonstrates how to define custom PageInfo attributes in XML, bind them to PDF form fields, and s... |
| [bind-image-to-xml-pdf-template](./bind-image-to-xml-pdf-template.cs) | Bind Image to XML Template and Generate PDF | `Document`, `XmlLoadOptions`, `Page` | Loads an XML template, finds an Image placeholder, sets its File property to an external image, a... |
| [bind-xml-data-to-pdf-after-placeholder-replacement](./bind-xml-data-to-pdf-after-placeholder-replacement.cs) | Replace XML Placeholders and Bind to PDF | `Document`, `BindXml`, `Save` | Shows how to load an XML template, replace runtime placeholder tokens, bind the updated XML to an... |
| ... | | | *and 565 more files* |

## Category Statistics
- Total examples: 595

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.CgmLoadOptions`
- `Aspose.Pdf.ConvertErrorAction`
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Document.Save`
- `Aspose.Pdf.EpubLoadOptions`
- `Aspose.Pdf.ExcelSaveOptions`
- `Aspose.Pdf.ExcelSaveOptions.ExcelFormat`
- `Aspose.Pdf.FileSpecification`
- `Aspose.Pdf.Image`
- `Aspose.Pdf.LoadOptions`
- `Aspose.Pdf.MarginInfo`
- `Aspose.Pdf.MdLoadOptions`
- `Aspose.Pdf.MhtLoadOptions`
- `Aspose.Pdf.Page`
- `Aspose.Pdf.Page.Paragraphs`

### Rules
- Load a PDF file {input_pdf} into an Aspose.Pdf.Document instance and call Document.Save({output_excel}, ExcelSaveOptions) to export to Excel.
- Set ExcelSaveOptions.Format = ExcelSaveOptions.ExcelFormat.XLSX to generate an .xlsx file instead of the default .xls.
- Set ExcelSaveOptions.InsertBlankColumnAtFirst = {bool} to control whether a blank column is added at the beginning of each worksheet.
- Set ExcelSaveOptions.MinimizeTheNumberOfWorksheets = {bool} to combine all PDF pages into a single worksheet when true.
- Create a {load_options} of type Aspose.Pdf.SvgLoadOptions and use it to instantiate a {doc} from an {input_svg} file path.

### Warnings
- The example assumes the presence of an input PDF file at the specified path.
- Output file paths are hard‑coded; in production code they should be configurable.
- The example assumes the CGM file exists at the specified path and that the Aspose.PDF license (if required) is already configured.
- The example assumes the presence of a valid Aspose.PDF license; without it, the output may contain a watermark.
- Placeholder {string_literal} is used for both input and output file paths; adjust as needed for your environment.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for conversion patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-20 | Run: `20261220_212925_5d394d`
<!-- AUTOGENERATED:END -->
