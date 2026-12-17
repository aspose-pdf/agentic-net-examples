---
name: accessibility
description: C# examples for accessibility using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - accessibility

> **Accessibility** in PDF using C# / .NET -- **110** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **accessibility** category.
This folder contains standalone C# examples for accessibility operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **accessibility**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (110/110 files) ← category-specific
- `using Aspose.Pdf.Tagged;` (101/110 files) ← category-specific
- `using Aspose.Pdf.LogicalStructure;` (98/110 files) ← category-specific
- `using Aspose.Pdf.Text;` (21/110 files)
- `using Aspose.Pdf.Annotations;` (6/110 files)
- `using Aspose.Pdf.Forms;` (2/110 files)
- `using Aspose.Pdf.Operators;` (1/110 files)
- `using System;` (110/110 files)
- `using System.IO;` (109/110 files)
- `using System.Linq;` (7/110 files)
- `using System.Collections.Generic;` (5/110 files)
- `using System.Text.Json;` (3/110 files)
- `using System.Text;` (2/110 files)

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
| [add-accessibility-note-to-tagged-pdf](./add-accessibility-note-to-tagged-pdf.cs) | Add Accessibility Note to Tagged PDF | `Document`, `ITaggedContent`, `NoteElement` | Shows how to load a tagged PDF, create a NoteElement, insert it into the structure tree, and save... |
| [add-accessible-paragraph-to-tagged-pdf](./add-accessible-paragraph-to-tagged-pdf.cs) | Add Accessible Paragraph Tag to PDF | `Document`, `ITaggedContent`, `StructureElement` | Demonstrates loading a PDF, preserving its existing tags, creating a new paragraph element in the... |
| [add-accessible-table-of-contents](./add-accessible-table-of-contents.cs) | Add Accessible Table of Contents to PDF | `Document`, `Page`, `TextFragment` | Shows how to insert a new page, create a tagged Table of Contents using Div and Paragraph element... |
| [add-accessible-textbox-form-field](./add-accessible-textbox-form-field.cs) | Create Interactive Tagged Form Field in PDF | `Document`, `Page`, `TextBoxField` | Demonstrates how to add an interactive text box to a PDF, register it in the AcroForm, create a /... |
| [add-accessible-toc-to-pdf](./add-accessible-toc-to-pdf.cs) | Add Accessible Table of Contents to Tagged PDF | `Document`, `ITaggedContent`, `StructureElement` | Demonstrates how to generate a PDF with an accessible Table of Contents by traversing the tagged ... |
| [add-accessible-toc-to-pdf__v2](./add-accessible-toc-to-pdf__v2.cs) | Add Accessible Table of Contents to PDF | `Document`, `ITaggedContent`, `TextFragment` | Shows how to insert a visual Table of Contents page, create a tagged structure tree with hierarch... |
| [add-alt-text-to-pdf-images](./add-alt-text-to-pdf-images.cs) | Set Image Alternate Text in PDF | `Document`, `Page`, `XImage` | Shows how to load a PDF with Aspose.Pdf, iterate through pages and image resources, assign descri... |
| [add-alt-text-to-pdf-images__v2](./add-alt-text-to-pdf-images__v2.cs) | Set Image Alt Text in PDF for Accessibility | `Document`, `Page`, `XImage` | Demonstrates loading a PDF with Aspose.Pdf, iterating through each page's image resources, assign... |
| [add-caption-to-image-in-tagged-pdf](./add-caption-to-image-in-tagged-pdf.cs) | Add Caption to Image Figure in Tagged PDF | `Document`, `ITaggedContent`, `StructureElement` | Loads a PDF, accesses its logical structure tree, creates a paragraph element as a caption, inser... |
| [add-custom-header-to-tagged-pdf-section](./add-custom-header-to-tagged-pdf-section.cs) | Add Custom Header to a Tagged PDF Section | `Document`, `ITaggedContent`, `StructureElement` | Demonstrates loading a tagged PDF, creating a new section with a custom header element, attaching... |
| [add-custom-tag-to-structure-element](./add-custom-tag-to-structure-element.cs) | Assign Custom Tags to PDF Structure Elements | `Document`, `ITaggedContent`, `SetTag` | Loads a tagged PDF, assigns custom tags to the root and a paragraph structure element, and saves ... |
| [add-custom-tagged-section-paragraph](./add-custom-tagged-section-paragraph.cs) | Add Custom Tagged Section and Paragraph to PDF | `Document`, `ITaggedContent`, `StructureElement` | Shows how to load a tagged PDF, create a SectElement and ParagraphElement with custom text, attac... |
| [add-custom-tagged-section-with-language](./add-custom-tagged-section-with-language.cs) | Add Custom Tagged Section with Language to PDF | `Document`, `ITaggedContent`, `SectElement` | Loads a tagged PDF, creates a new section element with a custom BDC tag, sets its language, adds ... |
| [add-footer-structure-element-to-tagged-pdf](./add-footer-structure-element-to-tagged-pdf.cs) | Add Footer to a Tagged PDF Using ITaggedContent | `Document`, `ITaggedContent`, `SetLanguage` | Demonstrates how to load a PDF, create a paragraph element as a footer, attach it to the tagged s... |
| [add-header-element-to-tagged-pdf](./add-header-element-to-tagged-pdf.cs) | Add Header Element to Tagged PDF | `Document`, `ITaggedContent`, `StructureElement` | Shows how to load a PDF, create a header structure element via ITaggedContent, attach it to the d... |
| [add-header-element-to-tagged-pdf__v2](./add-header-element-to-tagged-pdf__v2.cs) | Add Header Element to Tagged PDF | `Document`, `ITaggedContent`, `HeaderElement` | Loads a tagged PDF, creates a level‑1 header element, attaches it to the structure tree, and save... |
| [add-header-to-tagged-pdf](./add-header-to-tagged-pdf.cs) | Add Header Element with Styling to Tagged PDF | `Document`, `ITaggedContent`, `StructureElement` | Shows how to load a PDF, create a level‑1 header structure element, apply a 18‑point blue font us... |
| [add-hyperlink-to-tagged-pdf](./add-hyperlink-to-tagged-pdf.cs) | Add Tagged Link Element to PDF | `Document`, `ITaggedContent`, `CreateLinkElement` | Loads a PDF, creates a tagged link structure element, attaches it to the document's structure tre... |
| [add-image-with-alt-text-to-tagged-pdf](./add-image-with-alt-text-to-tagged-pdf.cs) | Add a Tagged Image to an Existing PDF | `Document`, `ITaggedContent`, `StructureElement` | Demonstrates loading a PDF while preserving its existing accessibility tags, inserting a new imag... |
| [add-italic-paragraph-to-tagged-pdf](./add-italic-paragraph-to-tagged-pdf.cs) | Add Italic Paragraph to Tagged PDF | `Document`, `ITaggedContent`, `StructureElement` | Shows how to load a PDF, create a paragraph structure element, apply an italic font style via Str... |
| [add-link-element-to-tagged-pdf-table](./add-link-element-to-tagged-pdf-table.cs) | Insert Link into Tagged PDF Table Cell | `Document`, `ITaggedContent`, `TableElement` | Loads a tagged PDF, creates a table in the structure tree, adds a clickable link element inside a... |
| [add-paragraph-element-to-tagged-pdf](./add-paragraph-element-to-tagged-pdf.cs) | Add Accessible Paragraph to PDF Using Tagged Content | `Document`, `ITaggedContent`, `StructureElement` | Demonstrates loading a PDF, creating a paragraph structure element via the ITaggedContent interfa... |
| [add-section-header-note-to-tagged-pdf](./add-section-header-note-to-tagged-pdf.cs) | Add Section with Header and Note to a Tagged PDF | `Document`, `ITaggedContent`, `SectElement` | Loads an existing PDF, creates a new section element with a level‑1 header and a note, attaches t... |
| [add-section-paragraph-span-to-tagged-pdf](./add-section-paragraph-span-to-tagged-pdf.cs) | Add Accessible Span to Tagged PDF | `Document`, `ITaggedContent`, `StructureElement` | Shows how to load a tagged PDF, create a paragraph and span element, attach them to the structure... |
| [add-section-with-hyperlink-to-tagged-pdf](./add-section-with-hyperlink-to-tagged-pdf.cs) | Add Section with Hyperlink to Tagged PDF | `Document`, `ITaggedContent`, `DivElement` | Demonstrates loading a tagged PDF, creating a new section with a paragraph and a clickable link, ... |
| [add-styled-paragraph-to-tagged-pdf](./add-styled-paragraph-to-tagged-pdf.cs) | Add Paragraph with Custom Font Size and Style to Tagged PDF | `Document`, `ITaggedContent`, `StructureElement` | The example loads an existing PDF, creates a paragraph structure element, sets its font size and ... |
| [add-table-border-to-tagged-pdf](./add-table-border-to-tagged-pdf.cs) | Style Table Borders in a Tagged PDF | `Document`, `TableAbsorber`, `AbsorbedTable` | Loads a tagged PDF, finds all tables using TableAbsorber, applies a solid black border to the tab... |
| [add-table-footer-to-tagged-pdf](./add-table-footer-to-tagged-pdf.cs) | Add Table Footer to Tagged PDF | `Document`, `ITaggedContent`, `StructureElement` | Demonstrates loading a tagged PDF, creating a table element, adding a table footer with a row and... |
| [add-table-footer-to-tagged-pdf__v2](./add-table-footer-to-tagged-pdf__v2.cs) | Set Table Footer Vertical Alignment in a Tagged PDF | `Document`, `ITaggedContent`, `TableElement` | Loads a tagged PDF, creates a table with header, body, and footer, sets the vertical alignment of... |
| [add-table-header-to-tagged-pdf](./add-table-header-to-tagged-pdf.cs) | Add Table Header to Tagged PDF | `Document`, `ITaggedContent`, `StructureElement` | Shows how to load a tagged PDF, create a table element with a header (thead) using the Aspose.Pdf... |
| ... | | | *and 80 more files* |

## Category Statistics
- Total examples: 110

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for accessibility patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-16 | Run: `20261216_232936_add21f`
<!-- AUTOGENERATED:END -->
