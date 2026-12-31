---
name: facades-conversion
description: C# examples for facades-conversion using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-conversion

> **Facades conversion** in PDF using C# / .NET -- **142** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-conversion** category.
This folder contains standalone C# examples for facades-conversion operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-conversion**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (119/142 files) ← category-specific
- `using Aspose.Pdf.Devices;` (101/142 files) ← category-specific
- `using Aspose.Pdf;` (67/142 files)
- `using Aspose.Pdf.Text;` (25/142 files)
- `using Aspose.Pdf.Drawing;` (1/142 files)
- `using Aspose.Pdf.Forms;` (1/142 files)
- `using System;` (142/142 files)
- `using System.IO;` (141/142 files)
- `using System.Drawing.Imaging;` (46/142 files)
- `using System.Drawing;` (15/142 files)
- `using System.Reflection;` (1/142 files)

## Common Code Pattern

Most files in this category use `PdfConverter` from `Aspose.Pdf.Facades`:

```csharp
PdfConverter tool = new PdfConverter();
tool.BindPdf("input.pdf");
// ... PdfConverter operations ...
tool.Save("output.pdf");
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [batch-convert-fdf-to-xml](./batch-convert-fdf-to-xml.cs) | Batch Convert FDF Files to XML | `FormDataConverter`, `ConvertFdfToXml` | Shows how to iterate through a folder of FDF files, convert each one to XML using Aspose.Pdf's Fo... |
| [batch-convert-xml-to-fdf](./batch-convert-xml-to-fdf.cs) | Batch Convert XML to FDF Using FormDataConverter | `FormDataConverter`, `ConvertXmlToFdf` | Shows how to iterate through a directory of XML files and convert each one to an FDF file with th... |
| [batch-convert-xml-to-fdf__v2](./batch-convert-xml-to-fdf__v2.cs) | Batch Convert XML Form Data to FDF Files | `FormDataConverter`, `ConvertXmlToFdf` | Shows how to iterate through a directory of XML form data files and convert each one to an FDF fi... |
| [convert-cropped-pdf-page-to-gif](./convert-cropped-pdf-page-to-gif.cs) | Convert PDF Page 5 to GIF Using CropBox | `Document`, `Rectangle`, `PdfConverter` | Demonstrates loading a PDF, setting a CropBox on page 5, and using PdfConverter to rasterize that... |
| [convert-dated-fdf-to-xml](./convert-dated-fdf-to-xml.cs) | Convert FDF to XML Preserving Date Stamp | `FormDataConverter`, `ConvertFdfToXml` | Demonstrates how to use Aspose.Pdf's FormDataConverter to transform an FDF file into XML while ke... |
| [convert-fdf-to-xml-and-archive](./convert-fdf-to-xml-and-archive.cs) | Convert FDF to XML and Archive the Result | `FormDataConverter`, `ConvertFdfToXml` | Shows how to use Aspose.Pdf's FormDataConverter to transform an FDF file into XML and then move t... |
| [convert-fdf-to-xml-preserve-hierarchy](./convert-fdf-to-xml-preserve-hierarchy.cs) | Convert FDF Files to XML While Preserving Folder Hierarchy | `FormDataConverter`, `ConvertFdfToXml` | Demonstrates how to recursively locate FDF files, convert each to XML using Aspose.Pdf's FormData... |
| [convert-fdf-to-xml-with-creation-date](./convert-fdf-to-xml-with-creation-date.cs) | Convert FDF to XML and Rename with Creation Date | `FormDataConverter`, `ConvertFdfToXml` | Shows how to use Aspose.Pdf's FormDataConverter to transform an FDF file into XML and then rename... |
| [convert-fdf-to-xml-with-formdataconverter](./convert-fdf-to-xml-with-formdataconverter.cs) | Convert FDF to XML with FormDataConverter | `FormDataConverter`, `ConvertFdfToXml` | Demonstrates how to use Aspose.Pdf's FormDataConverter to convert an FDF file to XML using FileSt... |
| [convert-fdf-to-xml-with-modified-filename](./convert-fdf-to-xml-with-modified-filename.cs) | Convert FDF to XML with Modified Filename using FormDataConv... | `FormDataConverter`, `ConvertFdfToXml` | Demonstrates how to convert an FDF file to XML using Aspose.Pdf's FormDataConverter and generate ... |
| [convert-fdf-to-xml](./convert-fdf-to-xml.cs) | Convert FDF File to XML | `FormDataConverter`, `ConvertFdfToXml` | Demonstrates how to convert a single FDF file to XML using Aspose.Pdf's FormDataConverter and sav... |
| [convert-fdf-to-xml__v2](./convert-fdf-to-xml__v2.cs) | Convert FDF to XML using FormDataConverter | `FormDataConverter`, `ConvertFdfToXml` | Shows how to convert an FDF file to XML with Aspose.Pdf.Facades.FormDataConverter, including path... |
| [convert-fdf-to-xml__v3](./convert-fdf-to-xml__v3.cs) | Convert FDF to XML using FormDataConverter | `FormDataConverter`, `ConvertFdfToXml` | Shows how to use Aspose.Pdf.Facades.FormDataConverter to transform an FDF file into an XML document. |
| [convert-fdf-to-xml__v4](./convert-fdf-to-xml__v4.cs) | Convert FDF Form Data to XML | `FormDataConverter`, `ConvertFdfToXml` | Shows how to read an FDF file and convert its form data into an XML file using Aspose.Pdf's FormD... |
| [convert-fdf-with-spaces-to-xml](./convert-fdf-with-spaces-to-xml.cs) | Convert FDF to XML with FormDataConverter and Stream Handlin... | `FormDataConverter`, `ConvertFdfToXml` | Demonstrates converting an FDF file whose name contains spaces to XML using Aspose.Pdf's FormData... |
| [convert-first-five-pdf-pages-to-jpeg](./convert-first-five-pdf-pages-to-jpeg.cs) | Convert First Five PDF Pages to JPEG Images | `PdfConverter`, `BindPdf`, `StartPage` | Demonstrates loading a PDF with PdfConverter, limiting the conversion to the first five pages, an... |
| [convert-first-four-pdf-pages-to-tiff](./convert-first-four-pdf-pages-to-tiff.cs) | Convert First Four PDF Pages to TIFF Images | `PdfConverter`, `BindPdf`, `DoConvert` | Shows how to load a PDF with PdfConverter, limit the conversion to pages 1‑4, and export each pag... |
| [convert-multiple-fdf-to-xml](./convert-multiple-fdf-to-xml.cs) | Convert Multiple FDF Files to XML Using FormDataConverter | `FormDataConverter`, `ConvertFdfToXml` | Demonstrates how to batch‑convert all FDF files in a folder to XML files with matching names usin... |
| [convert-pdf-page-to-bmp-cropbox-72dpi](./convert-pdf-page-to-bmp-cropbox-72dpi.cs) | Convert PDF Page 5 to BMP Using CropBox at 72 DPI | `PdfConverter`, `BindPdf`, `StartPage` | Demonstrates loading a PDF with PdfConverter, setting a 72 DPI resolution, using the default Crop... |
| [convert-pdf-page-to-bmp-with-font-substitution](./convert-pdf-page-to-bmp-with-font-substitution.cs) | Convert PDF Page 2 to BMP with Font Substitution | `Document`, `PdfConverter`, `BmpDevice` | Loads a PDF, configures fallback fonts via FontRepository, binds the document with PdfConverter, ... |
| [convert-pdf-page-to-bmp-with-font-substitution__v2](./convert-pdf-page-to-bmp-with-font-substitution__v2.cs) | Convert PDF Page to BMP with Font Substitution and 300 DPI | `PdfConverter`, `BindPdf`, `DoConvert` | Demonstrates loading a PDF, configuring font substitutions, setting a 300 DPI resolution, and con... |
| [convert-pdf-page-to-bmp-with-forms](./convert-pdf-page-to-bmp-with-forms.cs) | Convert PDF Page to BMP with Form Fields | `Document`, `BmpDevice`, `Resolution` | Loads a PDF, verifies that page 3 exists, and converts that page to a BMP image while rendering a... |
| [convert-pdf-page-to-gif-low-resolution](./convert-pdf-page-to-gif-low-resolution.cs) | Convert PDF Page to GIF with Low DPI and Font Substitution | `PdfConverter`, `BindPdf`, `DoConvert` | Demonstrates loading a PDF, applying a font substitution, converting page 5 to a low‑resolution (... |
| [convert-pdf-page-to-gif-with-font-substitution](./convert-pdf-page-to-gif-with-font-substitution.cs) | Convert PDF Page to GIF with Font Substitution | `FontRepository`, `SimpleFontSubstitution`, `Document` | Demonstrates mapping missing fonts via FontRepository.Substitutions, loading a PDF, and rendering... |
| [convert-pdf-page-to-gif-with-form-data](./convert-pdf-page-to-gif-with-form-data.cs) | Convert PDF Page with Form Data to GIF using PdfConverter | `Document`, `Flatten`, `PdfConverter` | Demonstrates loading a PDF, flattening form fields for production mode, and using PdfConverter to... |
| [convert-pdf-page-to-gif](./convert-pdf-page-to-gif.cs) | Convert Specific PDF Page to GIF using PdfConverter | `PdfConverter`, `BindPdf`, `StartPage` | Demonstrates loading a PDF with PdfConverter, restricting conversion to a single page, and saving... |
| [convert-pdf-page-to-high-res-gif](./convert-pdf-page-to-high-res-gif.cs) | Convert PDF Page to High-Resolution GIF | `PdfConverter`, `BindPdf`, `StartPage` | Shows how to load a PDF with PdfConverter, set a 300 DPI resolution, extract page 7 as a TIFF, an... |
| [convert-pdf-page-to-tiff](./convert-pdf-page-to-tiff.cs) | Convert Specific PDF Page to TIFF using PdfConverter | `Document`, `PdfConverter`, `BindPdf` | Shows how to load a PDF, bind it to PdfConverter, select page 4, and save that page as a TIFF image. |
| [convert-pdf-page4-to-tiff](./convert-pdf-page4-to-tiff.cs) | Convert PDF Page 4 to TIFF with Form Fields Rendered | `Document`, `BindPdf`, `StartPage` | Demonstrates loading a PDF, configuring PdfConverter to convert only page 4 at 300 dpi, and savin... |
| [convert-pdf-page6-to-tiff-72dpi-cropbox](./convert-pdf-page6-to-tiff-72dpi-cropbox.cs) | Convert PDF Page 6 to TIFF at 72 DPI | `PdfConverter`, `BindPdf`, `StartPage` | Shows how to load a PDF with PdfConverter, set a 72 DPI resolution, select page 6, and save it as... |
| ... | | | *and 112 more files* |

## Category Statistics
- Total examples: 142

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
- Review code examples in this folder for facades-conversion patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-30 | Run: `20261230_095532_56e54c`
<!-- AUTOGENERATED:END -->
