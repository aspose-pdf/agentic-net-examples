---
name: pages
description: C# examples for pages using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - pages

> **Pages** in PDF using C# / .NET -- **393** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **pages** category.
This folder contains standalone C# examples for pages operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **pages**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (393/393 files) ← category-specific
- `using Aspose.Pdf.Text;` (32/393 files)
- `using Aspose.Pdf.Drawing;` (6/393 files)
- `using Aspose.Pdf.Annotations;` (5/393 files)
- `using Aspose.Pdf.Facades;` (1/393 files)
- `using Aspose.Pdf.LogicalStructure;` (1/393 files)
- `using System;` (393/393 files)
- `using System.IO;` (392/393 files)
- `using System.Collections.Generic;` (15/393 files)
- `using System.Text.Json;` (4/393 files)
- `using System.Linq;` (2/393 files)
- `using System.Xml.Linq;` (2/393 files)
- `using System.Reflection;` (1/393 files)
- `using System.Text;` (1/393 files)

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
| [add-an-empty-page-at-the-end-copy-its-cropbox-from...](./add-an-empty-page-at-the-end-copy-its-cropbox-from-page-38-then-delete-source-page-38-and-save-both-pdfs.cs) | Add An Empty Page At The End Copy Its Cropbox From Page 38 T... | `Rectangle` | Add An Empty Page At The End Copy Its Cropbox From Page 38 Then Delete Source Page 38 And Save Bo... |
| [add-an-empty-page-at-the-end-then-move-it-to-desti...](./add-an-empty-page-at-the-end-then-move-it-to-destination-pdf-then-assign-its-cropbox-from-page-42-and-save-both-pdfs.cs) | Add An Empty Page At The End Then Move It To Destination Pdf... | `Rectangle` | Add An Empty Page At The End Then Move It To Destination Pdf Then Assign Its Cropbox From Page 42... |
| [add-bates-numbering-to-pdf-pages](./add-bates-numbering-to-pdf-pages.cs) | Add Bates Numbering Stamp to PDF Pages | `Document`, `PageNumberStamp`, `FontRepository` | Shows how to insert a Bates numbering stamp that starts at 1000 with a dash separator on every pa... |
| [add-bates-numbering-to-pdf-pages__v2](./add-bates-numbering-to-pdf-pages__v2.cs) | Add Bates Numbering to PDF Pages | `Document`, `AddStamp`, `TextStamp` | Shows how to insert year‑based Bates numbers (e.g., 2026‑0001) on each page of a PDF using Aspose... |
| [add-bates-numbering-with-custom-prefix-suffix](./add-bates-numbering-with-custom-prefix-suffix.cs) | Add Bates Numbering with Custom Prefix and Suffix to PDF | `Document`, `TextStamp`, `FindFont` | Demonstrates how to apply Bates numbering to every page of a PDF using Aspose.Pdf's TextStamp wit... |
| [add-bates-numbering-with-prefix](./add-bates-numbering-with-prefix.cs) | Add Bates Numbering with Prefix to PDF Pages | `Document`, `FindFont`, `TextStamp` | Shows how to load a PDF, iterate over its pages, and apply an alphanumeric Bates number stamp (e.... |
| [add-blank-page-and-retrieve-size](./add-blank-page-and-retrieve-size.cs) | Add Blank Page and Retrieve Its Size | `Document`, `Page`, `PageInfo` | Opens an existing PDF, appends a blank page, reads the page's default width and height, writes th... |
| [add-blank-page-custom-size-rotation](./add-blank-page-custom-size-rotation.cs) | Add Blank Page with Custom Size and Rotation to PDF | `Document`, `Page`, `PageInfo` | Demonstrates how to open an existing PDF, add a new blank page, set its dimensions to 350 × 450 p... |
| [add-blank-page-custom-size-rotation__v2](./add-blank-page-custom-size-rotation__v2.cs) | Add Blank Page with Custom Size and Rotation to PDF | `Document`, `Save`, `Page` | Shows how to open an existing PDF, add a new blank page, set its size to 450 × 600 points, rotate... |
| [add-blank-page-custom-size](./add-blank-page-custom-size.cs) | Add Blank Page with Custom Size to PDF | `Document`, `Page`, `SetPageSize` | Shows how to open an existing PDF, add a new blank page, set its size to 500 × 500 points, and sa... |
| [add-blank-page-delete-first-page](./add-blank-page-delete-first-page.cs) | Add Blank Page and Delete First Page in PDF | `Document`, `Pages`, `Add` | Demonstrates how to load a PDF, append a blank page, remove the original first page, and save the... |
| [add-blank-page-move-to-index](./add-blank-page-move-to-index.cs) | Add Blank Page and Move It to Specific Position in PDF | `Document`, `Page`, `Add` | Demonstrates how to append an empty page to a PDF, then reposition that page to a given index and... |
| [add-blank-page-resize-600x600](./add-blank-page-resize-600x600.cs) | Add Blank Page and Resize to 600×600 Points | `Document`, `Page`, `PageInfo` | Shows how to load a PDF, add a new blank page, read its default dimensions, set the page size to ... |
| [add-blank-page-rotate-delete-pdf-page](./add-blank-page-rotate-delete-pdf-page.cs) | Add Blank Page, Rotate, and Delete PDF Page | `Document`, `Page`, `Rotation` | Shows how to load a PDF, add a blank page, rotate it 90 degrees clockwise, delete the original fi... |
| [add-blank-page-rotate-delete-pdf](./add-blank-page-rotate-delete-pdf.cs) | Add Blank Page, Rotate It, and Delete a PDF Page | `Document`, `Page`, `Rotation` | Demonstrates how to load a PDF, append a blank page, rotate that page 90° clockwise, remove page ... |
| [add-blank-page-to-pdf__v3](./add-blank-page-to-pdf__v3.cs) | Add Blank Page to PDF Document | `Document`, `Document(string)`, `Pages` | Demonstrates how to open an existing PDF, append a blank page at the end, and save the modified d... |
| [add-blank-page-to-pdf__v4](./add-blank-page-to-pdf__v4.cs) | Add Blank Page to PDF | `Document`, `Pages`, `Add` | Shows how to load an existing PDF with Aspose.Pdf, insert a new blank page using Document.Pages.A... |
| [add-blank-pages-and-get-sizes](./add-blank-pages-and-get-sizes.cs) | Add Blank Pages and Retrieve Their Sizes | `Document`, `Pages`, `Save` | Loads a PDF, appends three blank pages, writes the width and height of each new page to a text fi... |
| [add-blank-pages-rotate-pdf](./add-blank-pages-rotate-pdf.cs) | Add Blank Pages and Rotate a PDF Page | `Document`, `Pages`, `Save` | The example loads an existing PDF, appends three blank pages, rotates the second added page by 90... |
| [add-blank-pages-rotate-third](./add-blank-pages-rotate-third.cs) | Add Blank Pages and Rotate Third Page in PDF | `Document`, `Pages`, `Save` | Shows how to open an existing PDF, append three blank pages, rotate the third added page 90 degre... |
| [add-blank-pages-to-pdf](./add-blank-pages-to-pdf.cs) | Add Blank Pages to PDF | `Document`, `Pages`, `Add` | Shows how to load an existing PDF, append three blank pages sequentially, and save the expanded d... |
| [add-blank-pages-update-layout](./add-blank-pages-update-layout.cs) | Add Blank Pages and Update Layout in PDF | `Document`, `Page`, `Add` | Shows how to append blank pages to an existing PDF, reprocess paragraphs to refresh the layout, a... |
| [add-blank-rotated-page-to-pdf](./add-blank-rotated-page-to-pdf.cs) | Add Blank Rotated Page to PDF | `Document`, `Save`, `Add` | Shows how to load an existing PDF, append a blank page, rotate it 90 degrees clockwise, and save ... |
| [add-bold-uppercase-header-to-pdf-pages](./add-bold-uppercase-header-to-pdf-pages.cs) | Add Bold Header to Each PDF Page | `Document`, `Page`, `TextFragment` | Shows how to open a PDF, loop through all pages, and insert a bold uppercase header near the top ... |
| [add-chapter-page-numbers-to-pdf](./add-chapter-page-numbers-to-pdf.cs) | Insert Chapter‑Prefixed Page Numbers into PDF | `Document`, `Page`, `TextFragment` | Demonstrates how to load a PDF with Aspose.Pdf, iterate through its pages, and add a custom "Chap... |
| [add-curved-text-watermark-to-pdf-pages](./add-curved-text-watermark-to-pdf-pages.cs) | Add Curved Text Watermark to PDF Pages | `Document`, `Page`, `TextFragment` | Shows how to place a watermark that follows a cubic Bézier curve across each page of a PDF using ... |
| [add-custom-page-numbers-to-pdf](./add-custom-page-numbers-to-pdf.cs) | Insert Custom Page Numbers into PDF | `Document`, `Page`, `TextFragment` | Shows how to add a "Page X of Y" footer to every page of a PDF using Aspose.Pdf. |
| [add-custom-sized-blank-page-to-pdf](./add-custom-sized-blank-page-to-pdf.cs) | Add Custom Sized Blank Page to PDF | `Document`, `Page`, `Save` | Demonstrates loading an existing PDF, adding a new blank page, setting its dimensions to 500 × 70... |
| [add-custom-sized-page-to-pdf](./add-custom-sized-page-to-pdf.cs) | Add Custom-Sized Page to PDF | `Document`, `Page`, `PageInfo` | The example opens (or creates) a PDF, adds a new page, sets its dimensions to 600 × 800 points, a... |
| [add-custom-sized-rotated-blank-page](./add-custom-sized-rotated-blank-page.cs) | Add Custom Sized Rotated Blank Page to PDF | `Document`, `Page`, `SetPageSize` | Demonstrates how to open an existing PDF, append a new blank page with a custom size, rotate it 9... |
| ... | | | *and 363 more files* |

## Category Statistics
- Total examples: 393

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.BackgroundArtifact`
- `Aspose.Pdf.ColorType`
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Document.Pages`
- `Aspose.Pdf.Document.Save`
- `Aspose.Pdf.Page`
- `Aspose.Pdf.Page.GetPageRect(bool)`
- `Aspose.Pdf.PageCollection`
- `Aspose.Pdf.PageCollection.Add`
- `Aspose.Pdf.Rotation`
- `Aspose.Pdf.Text.TextFragment`

### Rules
- Load a PDF into a {doc} using new Document({input_pdf}).
- Delete a particular page by invoking {doc}.Pages.Delete({int}) where the integer is the 1‑based page number.
- Persist the changes by calling {doc}.Save({output_pdf}).
- Instantiate a {doc} by calling new Document({input_pdf}) to load a PDF file.
- Read the total number of pages via {doc}.Pages.Count after the document is successfully loaded.

### Warnings
- The Delete method expects a 1‑based page index and will throw if the index is out of range.
- The helper method RunExamples.GetDataDir_AsposePdf_Pages() is external to this snippet and must provide a valid directory path.
- The added page inherits the default page size of the document; specify size explicitly if a different layout is required.
- The Add method copies all pages; selective page ranges require additional filtering.
- If {output_pdf} already exists it will be overwritten without warning.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for pages patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-06 | Run: `20261206_201846_d786e6`
<!-- AUTOGENERATED:END -->
