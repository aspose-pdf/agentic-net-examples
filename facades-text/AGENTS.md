---
name: facades-text
description: C# examples for facades-text using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-text

> **Facades text** in PDF using C# / .NET -- **57** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-text** category.
This folder contains standalone C# examples for facades-text operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-text**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (39/57 files) ← category-specific
- `using Aspose.Pdf.Text;` (39/57 files) ← category-specific
- `using Aspose.Pdf;` (38/57 files) ← category-specific
- `using Aspose.Pdf.Drawing;` (1/57 files)
- `using System;` (57/57 files)
- `using System.IO;` (57/57 files)
- `using System.Drawing;` (16/57 files)
- `using System.Text;` (1/57 files)

## Common Code Pattern

Most files in this category use `PdfContentEditor` from `Aspose.Pdf.Facades`:

```csharp
PdfContentEditor tool = new PdfContentEditor();
tool.BindPdf("input.pdf");
// ... PdfContentEditor operations ...
tool.Save("output.pdf");
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [add-bold-formatted-text-to-pdf-page](./add-bold-formatted-text-to-pdf-page.cs) | Add Bold Formatted Text to a Specific PDF Page | `PdfFileMend`, `BindPdf`, `AddText` | Demonstrates how to bind an existing PDF with PdfFileMend, create a bold FormattedText object, pl... |
| [add-formatted-rtf-text-to-pdf-page](./add-formatted-rtf-text-to-pdf-page.cs) | Add Formatted RTF Text to a Specific PDF Page | `PdfFileMend`, `FormattedText`, `BindPdf` | Shows how to bind an existing PDF, create a FormattedText object from an RTF file, place it on pa... |
| [add-formatted-text-stamps-to-multiple-pdf-pages](./add-formatted-text-stamps-to-multiple-pdf-pages.cs) | Add Formatted Text Stamps to Multiple PDF Pages | `BindPdf`, `Document`, `TextStamp` | Shows how to bind a PDF with PdfFileMend, place several formatted TextStamp objects on different ... |
| [add-formatted-text-to-page-with-pdffilemend](./add-formatted-text-to-page-with-pdffilemend.cs) | Add Formatted Text to Specific Page Using PdfFileMend | `PdfFileMend`, `BindPdf`, `FormattedText` | Shows how to bind a PDF, create formatted text, and place it inside a defined rectangle on page 1... |
| [add-formatted-text-to-pdf-page](./add-formatted-text-to-pdf-page.cs) | Add Formatted Text to Specific PDF Page using PdfFileMend | `PdfFileMend`, `FormattedText`, `BindPdf` | Demonstrates binding a PDF, creating formatted text, placing it on page four at coordinates (200,... |
| [add-formatted-text-to-pdf-page__v2](./add-formatted-text-to-pdf-page__v2.cs) | Add Formatted Text to PDF Page with PdfFileMend | `PdfFileMend`, `BindPdf`, `AddText` | Binds an existing PDF, creates a FormattedText object, and adds the text "Underline Example" to p... |
| [add-formatted-text-to-pdf-page__v3](./add-formatted-text-to-pdf-page__v3.cs) | Add Formatted Text with Line Breaks to a PDF Page using PdfF... | `PdfFileMend`, `BindPdf`, `AddText` | Demonstrates how to bind an existing PDF, create a FormattedText object containing line breaks, p... |
| [add-formatted-text-to-pdf-page__v4](./add-formatted-text-to-pdf-page__v4.cs) | Add Formatted Text to Specific PDF Page Using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddText` | Shows how to bind an existing PDF, insert formatted text inside a rectangle on page 9 without wor... |
| [add-formatted-text-to-pdf-page__v5](./add-formatted-text-to-pdf-page__v5.cs) | Add Formatted Text to Specific PDF Page | `PdfFileMend`, `BindPdf`, `AddText` | Shows how to bind an existing PDF with PdfFileMend, create a FormattedText object, place it on pa... |
| [add-formatted-text-to-pdf-page__v6](./add-formatted-text-to-pdf-page__v6.cs) | Add Formatted Text to Specific PDF Page using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddText` | Demonstrates binding an existing PDF with PdfFileMend, creating a FormattedText object, and placi... |
| [add-formatted-text-to-pdf-page__v7](./add-formatted-text-to-pdf-page__v7.cs) | Add Formatted Text to Specific PDF Page | `FormattedText`, `PdfFileMend`, `BindPdf` | Shows how to bind an existing PDF, create a FormattedText object, place it on page 30, and save t... |
| [add-formatted-text-to-pdf-page__v8](./add-formatted-text-to-pdf-page__v8.cs) | Add Formatted Text to Specific PDF Page Using PdfFileMend | `PdfFileMend`, `BindPdf`, `FormattedText` | Shows how to bind a PDF, create a FormattedText with line breaks, place it on page 37 inside a de... |
| [add-formatted-text-to-pdf](./add-formatted-text-to-pdf.cs) | Add Formatted Text to PDF Using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddText` | Shows how to bind an existing PDF with PdfFileMend, create a FormattedText object, place "Hello W... |
| [add-hyperlinked-text-to-pdf-page](./add-hyperlinked-text-to-pdf-page.cs) | Add Hyperlinked Text to a Specific PDF Page | `PdfFileMend`, `PdfFileInfo`, `PdfContentEditor` | Demonstrates how to bind a PDF, place formatted text on page 38, and overlay a clickable web link... |
| [add-hyperlinks-to-phrase-occurrences](./add-hyperlinks-to-phrase-occurrences.cs) | Add Hyperlinks to Phrase Occurrences in PDF | `Document`, `PdfContentEditor`, `TextFragmentAbsorber` | Shows how to load a PDF, search for a specific phrase, and overlay web‑link annotations on each m... |
| [add-multi-line-formatted-text-to-pdf](./add-multi-line-formatted-text-to-pdf.cs) | Add Multi-line Formatted Text to a PDF Page Using PdfFileMen... | `PdfFileMend`, `BindPdf`, `AddText` | Demonstrates binding an existing PDF, creating formatted text lines, placing them on page two wit... |
| [add-multiple-formatted-text-blocks-to-pdf-page](./add-multiple-formatted-text-blocks-to-pdf-page.cs) | Add Multiple Formatted Text Blocks to a Specific PDF Page | `PdfFileMend`, `FormattedText`, `BindPdf` | Shows how to bind a PDF with PdfFileMend, create FormattedText objects, place three text blocks o... |
| [add-text-with-custom-border-polygon](./add-text-with-custom-border-polygon.cs) | Add Text with Custom Border Polygon to PDF | `Document`, `Page`, `TextFragment` | Shows how to load a PDF, place a TextFragment at a given position, draw a red rectangular border ... |
| [add-web-links-to-bold-headings](./add-web-links-to-bold-headings.cs) | Add Web Links to Bold Headings in PDF | `Document`, `PdfContentEditor`, `CreateWebLink` | Loads a PDF, extracts bold text fragments (headings) using TextFragmentAbsorber, creates clickabl... |
| [add-web-links-to-bold-section-titles](./add-web-links-to-bold-section-titles.cs) | Add Web Links to Bold Section Titles in PDF | `Document`, `PdfContentEditor`, `TextFragmentAbsorber` | Loads a PDF, extracts bold text fragments, creates web‑link annotations over those fragments, and... |
| [add-wrapped-paragraph-to-pdf-page](./add-wrapped-paragraph-to-pdf-page.cs) | Add Wrapped Paragraph to Specific PDF Page | `PdfFileMend`, `BindPdf`, `AddText` | Demonstrates binding a PDF with PdfFileMend, enabling word‑wrap, and inserting a paragraph into p... |
| [add-wrapped-text-to-pdf-page](./add-wrapped-text-to-pdf-page.cs) | Add Wrapped Text to Specific PDF Page Using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddText` | Demonstrates binding a PDF, setting word‑wrap mode, and adding text inside a rectangle on page 10... |
| [add-wrapped-text-to-pdf-page__v2](./add-wrapped-text-to-pdf-page__v2.cs) | Add Wrapped Text to Specific PDF Page Using PdfFileMend | `PdfFileMend`, `BindPdf`, `AddText` | Shows how to bind a PDF, enable word‑wrap, and insert formatted text that automatically wraps wit... |
| [add-wrapped-text-to-pdf-page__v3](./add-wrapped-text-to-pdf-page__v3.cs) | Add Wrapped Text to Specific PDF Page Using PdfFileMend | `PdfFileMend`, `BindPdf`, `WrapMode` | Demonstrates binding an existing PDF, setting word‑wrap mode to ByWords, and adding text inside a... |
| [add-wrapped-text-to-rectangle-on-pdf-page](./add-wrapped-text-to-rectangle-on-pdf-page.cs) | Add Wrapped Text to Specific Rectangle on PDF Page | `PdfFileMend`, `BindPdf`, `AddText` | Shows how to bind an existing PDF with PdfFileMend, set word‑wrap mode, and insert formatted text... |
| [replace-approved-with-rejected-page-2](./replace-approved-with-rejected-page-2.cs) | Replace 'Approved' with 'Rejected' on Page 2 and Apply Bold ... | `Document`, `TextFragmentAbsorber`, `TextFragment` | Demonstrates loading a PDF, locating the word "Approved" on the second page, replacing it with "R... |
| [replace-confidential-with-public-page-8](./replace-confidential-with-public-page-8.cs) | Replace 'Confidential' with 'Public' on Page 8 and Apply For... | `Document`, `TextFragmentAbsorber`, `TextSearchOptions` | Shows how to search for a specific word on a particular PDF page, replace it with new text, and a... |
| [replace-draft-with-approved-purple](./replace-draft-with-approved-purple.cs) | Replace 'Draft' with 'Approved' and Set Purple Color in PDF | `Document`, `TextFragmentAbsorber`, `TextSearchOptions` | Demonstrates loading a PDF, finding all occurrences of the word "Draft" using TextFragmentAbsorbe... |
| [replace-draft-with-final-and-set-font-size](./replace-draft-with-final-and-set-font-size.cs) | Replace Text and Adjust Font Size in PDF | `Document`, `TextFragmentAbsorber`, `TextFragment` | Shows how to locate the word "Draft" in a PDF, replace it with "Final", and change the font size ... |
| [replace-draft-with-final-on-page-5](./replace-draft-with-final-on-page-5.cs) | Replace "Draft" with "Final" on PDF Page 5 | `Document`, `TextFragmentAbsorber`, `TextFragment` | Demonstrates how to load a PDF with Aspose.Pdf, locate the word "Draft" on a specific page using ... |
| ... | | | *and 27 more files* |

## Category Statistics
- Total examples: 57

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Facades.EncodingType`
- `Aspose.Pdf.Facades.FontStyle`
- `Aspose.Pdf.Facades.FormattedText`
- `Aspose.Pdf.Facades.PdfContentEditor`
- `Aspose.Pdf.Facades.PdfContentEditor.BindPdf(string)`
- `Aspose.Pdf.Facades.PdfContentEditor.ReplaceText(string, string)`
- `Aspose.Pdf.Facades.PdfContentEditor.Save(string)`
- `Aspose.Pdf.Facades.PdfExtractor`
- `Aspose.Pdf.Facades.PdfExtractor.BindPdf`
- `Aspose.Pdf.Facades.PdfExtractor.ExtractText`
- `Aspose.Pdf.Facades.PdfExtractor.GetNextPageText`
- `Aspose.Pdf.Facades.PdfExtractor.HasNextPageText`
- `Aspose.Pdf.Facades.PdfFileMend`
- `Aspose.Pdf.Facades.WordWrapMode`

### Rules
- BindPdf({input_pdf}) must be called on a PdfContentEditor instance before any editing methods such as ReplaceText.
- ReplaceText({text_fragment}, {page}, {text_fragment}) replaces all occurrences of the first text fragment on the specified 1‑based page with the second text fragment.
- Save({output_pdf}) persists the edited PDF; it should be invoked after all edit operations are completed.
- Instantiate a PdfExtractor, bind the source PDF via BindPdf({input_pdf}), and invoke ExtractText() to perform text extraction.
- Call GetText({output_stream}) to write the extracted text into a stream, then reset the stream position (Seek to 0) before reading.

### Warnings
- Page numbers are 1‑based; passing 0 will cause an error.
- ReplaceText operates only on the specified page and replaces every matching occurrence on that page.
- The example uses Encoding.Unicode; depending on the PDF's actual encoding, a different Encoding may be required.
- GetText writes to the provided stream; the stream must be rewound before reading.
- The example assumes the extracted text is Unicode; different PDFs may require a different encoding.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-text patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-02 | Run: `20261202_040913_ed64d8`
<!-- AUTOGENERATED:END -->
