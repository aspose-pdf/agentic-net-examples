# Aspose.PDF for .NET — Agentic Examples

Agentic, build-validated C# code examples for **Aspose.PDF for .NET** covering PDF creation, conversion, editing, annotations, forms, digital signatures, and text extraction. Every example compiles and runs successfully. Includes `AGENTS.md` guides optimized for AI coding agents.

## Overview

This repository provides working code examples demonstrating Aspose.PDF for .NET capabilities. All examples are automatically generated, compiled, and validated using the Aspose.PDF Examples Generator.

| Metric | Value |
|--------|-------|
| Total examples | 940 |
| Categories | 10 |
| Target framework | net10.0 |
| Aspose.PDF version | 26.11.0 |
| Last updated | 2026-12-09 |

## For AI Coding Agents

This repository is structured for direct use by AI coding agents and LLM-powered tools:

- **[`AGENTS.md`](./AGENTS.md)** — root-level guide covering API surface, anti-patterns, and category tips
- **Per-category `AGENTS.md`** — targeted guidance inside each category folder
- **[`index.json`](./index.json)** — machine-readable manifest of all 940 examples with metadata
- **[`llms.txt`](./llms.txt)** — plain-markdown summary for LLM tools, linking every category

## Categories

| Category | Examples | Agent Guide |
|----------|----------|-------------|
| [`Accessibility and Tagged PDFs`](./Accessibility and Tagged PDFs/README.md) | 70 | [AGENTS.md](./Accessibility and Tagged PDFs/AGENTS.md) |
| [`Basic Operations`](./Basic Operations/README.md) | 78 | [AGENTS.md](./Basic Operations/AGENTS.md) |
| [`Compare PDF`](./Compare PDF/README.md) | 30 | [AGENTS.md](./Compare PDF/AGENTS.md) |
| [`Conversion`](./Conversion/README.md) | 230 | [AGENTS.md](./Conversion/AGENTS.md) |
| [`Document`](./Document/README.md) | 72 | [AGENTS.md](./Document/AGENTS.md) |
| [`Facades - AcroForms`](./Facades - AcroForms/README.md) | 35 | [AGENTS.md](./Facades - AcroForms/AGENTS.md) |
| [`Working With Text`](./Working With Text/README.md) | 62 | [AGENTS.md](./Working With Text/AGENTS.md) |
| [`Working with Annotations`](./Working with Annotations/README.md) | 252 | [AGENTS.md](./Working with Annotations/AGENTS.md) |
| [`Working with Attachments`](./Working with Attachments/README.md) | 95 | [AGENTS.md](./Working with Attachments/AGENTS.md) |
| [`Working with XML`](./Working with XML/README.md) | 16 | [AGENTS.md](./Working with XML/AGENTS.md) |

Each category contains standalone `.cs` files that can be compiled and run independently. Click a category name for the full list of its examples.

## Frequently Asked Questions

### How do I create a new PDF from scratch in Aspose.PDF for .NET?

Instantiate `Aspose.Pdf.Document`, add pages via `doc.Pages.Add()`, then `doc.Save("output.pdf")`. See the `basic-operations` and `document` category folders for working examples.

### How do I convert a PDF to DOCX, HTML, or an image in Aspose.PDF for .NET?

Load the source with `new Document(path)`, then `doc.Save(target, SaveFormat.DocX)` (or `Html` / `Xps` / `Tiff` / etc.). Per-format examples live in the `conversion` and `facades-convert-documents` folders.

### How do I extract text from a PDF in Aspose.PDF for .NET?

Use `TextAbsorber` (page-level) or `TextFragmentAbsorber` (search-based). Examples of both patterns live in `working-with-text` and `facades-extract-images-and-text`.

### How do I add form fields (text boxes, checkboxes, radio buttons) to a PDF?

Use `TextBoxField`, `CheckboxField` (lowercase 'b'!), `RadioButtonField`, `ButtonField` -- all in the `Aspose.Pdf.Forms` namespace. Attach with `doc.Form.Add(field, pageNum)`. See `working-with-forms` and `facades-forms` for complete examples.

### How do I digitally sign a PDF in Aspose.PDF for .NET?

Use `PdfFileSignature` (facades) or `SignatureField` + `PkcsSignature` (core API). Load a PFX certificate with `new PdfFileSignature(document)`, then `Sign(...)`. See `securing-and-signing-pdf` and `facades-sign-documents` for working end-to-end examples.

### How do I encrypt or decrypt a PDF in Aspose.PDF for .NET?

Call `doc.Encrypt(userPass, ownerPass, DocumentPrivilege.ForbidAll, CryptoAlgorithm.AESx256, false)` before Save, or `new Document(path, password)` to open an encrypted PDF. Examples in `securing-and-signing-pdf` and `facades-secure-documents`.

### How do I add bookmarks or an outline / TOC to a PDF?

Create `OutlineItemCollection` (the type doubles as both node and child container -- there is no separate `OutlineItem` singular type in Aspose.PDF), set Title / Action / Open, then `doc.Outlines.Add(item)` or `parent.Add(child)`. Examples in `facades-bookmarks`.

### How do I add annotations (highlights, comments, stamps) to a PDF?

Annotation types live in `Aspose.Pdf.Annotations` (`HighlightAnnotation`, `TextAnnotation`, `StampAnnotation`, `LinkAnnotation`, `SquareAnnotation`, etc.). Attach via `page.Annotations.Add(annotation)`. See `working-with-annotations` and `facades-annotations`.

### How do I merge or split PDFs in Aspose.PDF for .NET?

Merge with `PdfFileEditor.Concatenate(...)`. Split by page range with `PdfFileEditor.SplitFromFirst / SplitToEnd / SplitFromFile`. See `facades-edit-document` for both patterns.

### How do I convert a PDF to PDF/A for archival compliance?

Load the document, then `doc.Convert(logStream, PdfFormat.PDF_A_1B, ConvertErrorAction.Delete)` (or PDF_A_2B / PDF_A_3B). Save and the resulting file is PDF/A-compliant. See `conversion` for full samples.

### Can these examples be used by AI coding agents like Claude, Copilot, or Cursor?

Yes -- the repository ships an `AGENTS.md` at root and one per category, an `llms.txt` summary, a `README.md` in every category listing each example, and a machine-readable `index.json`. Point your agent at the repository and it can find and read the examples directly.

### Do I need an Aspose.PDF license to run these examples?

The library runs in evaluation mode without a license (with page-count and collection-size limits). For production use, apply a license via `new License().SetLicense(path)`. Purchase / trial options: https://purchase.aspose.com/buy.

## Getting Started

### Prerequisites
- .NET SDK (net10.0 or compatible version)
- Aspose.PDF for .NET NuGet package (26.11.0)
- Valid Aspose license (for production use)

### Running Examples

Each example is a self-contained C# file. To run an example:

```bash
cd <CategoryFolder>
dotnet new console -o ExampleProject
cd ExampleProject
dotnet add package Aspose.PDF --version 26.11.0
# Copy the example .cs file as Program.cs
dotnet run
```

## Code Patterns

### Loading a PDF
```csharp
using (Document pdfDoc = new Document("input.pdf"))
{
    // Work with document
}
```

### Error Handling
```csharp
if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"Error: File not found - {inputPath}");
    return;
}

try
{
    // Operations
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
}
```

### Important Notes
- **One-based indexing**: Aspose.PDF uses 1-based page indexing (`Pages[1]` = first page)
- **Deterministic cleanup**: All IDisposable objects wrapped in `using` blocks
- **Console output**: Success/error messages written to Console.WriteLine/Console.Error
- **Fully qualified types**: Use `Aspose.Pdf.Drawing.Path` (not bare `Path`) to avoid ambiguity with `System.IO.Path`

## Agentic .NET Ecosystem

Other Aspose products with agentic, build-validated example repositories:

| Product | Repository | Focus |
|---------|-----------|-------|
| Aspose.Words for .NET | [aspose-words/agentic-net-examples](https://github.com/aspose-words/agentic-net-examples) | Word processing, DOCX, mail merge |
| Aspose.Cells for .NET | [aspose-cells/agentic-net-examples](https://github.com/aspose-cells/agentic-net-examples) | Spreadsheets, Excel, charts |
| Aspose.HTML for .NET | [aspose-html/agentic-net-examples](https://github.com/aspose-html/agentic-net-examples) | HTML conversion, DOM editing |
| Aspose.Imaging for .NET | [aspose-imaging/agentic-net-examples](https://github.com/aspose-imaging/agentic-net-examples) | Image conversion, manipulation |
| Aspose.Slides for .NET | [aspose-slides/agentic-net-examples](https://github.com/aspose-slides/agentic-net-examples) | Presentations, PowerPoint |
| Aspose.Email for .NET | [aspose-email/agentic-net-examples](https://github.com/aspose-email/agentic-net-examples) | Email, calendars, messaging |
| Aspose.BarCode for .NET | [aspose-barcode/agentic-net-examples](https://github.com/aspose-barcode/agentic-net-examples) | Barcode generation and recognition |

## Related Resources

### Official Documentation
- [Aspose.PDF for .NET Documentation](https://docs.aspose.com/pdf/net/) — Guides, tutorials, and feature overviews
- [API Reference](https://reference.aspose.com/pdf/net/) — Complete class/method reference
- [Release Notes](https://releases.aspose.com/pdf/net/release-notes/) — Version history and changelogs

### Downloads & Packages
- [NuGet Package](https://www.nuget.org/packages/Aspose.PDF) — Install via `dotnet add package Aspose.PDF`
- [Direct Downloads](https://releases.aspose.com/pdf/net/) — MSI/ZIP installers and DLLs

### Community & Support
- [Aspose.PDF Forum](https://forum.aspose.com/c/pdf/10) — Community Q&A and official support
- [Aspose Blog - PDF](https://blog.aspose.com/category/pdf/) — Tutorials, tips, and product updates
- [GitHub Issues](https://github.com/aspose-pdf/agentic-net-examples/issues) — Bug reports and feature requests

### Licensing & Purchase
- [Purchase](https://purchase.aspose.com/buy) — Commercial license options
- [Temporary License](https://purchase.aspose.com/temporary-license/) — Full-feature evaluation license

## License

All examples use [Aspose.PDF for .NET](https://products.aspose.com/pdf/net/) and require a valid license for production use. See [licensing options](https://purchase.aspose.com/buy).

---

*Maintained by an [agentic example generation workflow](https://metrics.aspose.com/agents/sections/examples) | For AI-friendly guidance, see [AGENTS.md](./AGENTS.md) | Last updated: 2026-12-09*
