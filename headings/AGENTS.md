---
name: headings
description: C# examples for headings using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - headings

> **Headings** in PDF using C# / .NET -- **39** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **headings** category.
This folder contains standalone C# examples for headings operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **headings**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (39/39 files) ← category-specific
- `using Aspose.Pdf.Text;` (35/39 files) ← category-specific
- `using Aspose.Pdf.Annotations;` (3/39 files)
- `using Aspose.Pdf.Drawing;` (2/39 files)
- `using Aspose.Pdf.LogicalStructure;` (1/39 files)
- `using Aspose.Pdf.Tagged;` (1/39 files)
- `using System;` (39/39 files)
- `using System.IO;` (21/39 files)
- `using System.Reflection;` (1/39 files)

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
| [add-heading-to-pdf](./add-heading-to-pdf.cs) | Add Heading to PDF with NumberingStyle | `Document`, `Page`, `TextFragment` | Demonstrates creating a PDF, adding a heading using a TextFragment, applying basic styling, refer... |
| [add-headings-numbering-styles](./add-headings-numbering-styles.cs) | Add Headings with Different Numbering Styles to PDF | `Document`, `Page`, `MarginInfo` | Demonstrates how to add a new page, set its margins, and insert three headings each using a disti... |
| [add-hierarchical-toc-to-pdf](./add-hierarchical-toc-to-pdf.cs) | Add Hierarchical Table of Contents to PDF | `Document`, `OutlineCollection`, `OutlineItemCollection` | Demonstrates how to create a multi‑level outline (TOC) in a PDF using Aspose.Pdf by adding Chapte... |
| [add-numbered-heading-floating-box-adjust-margins](./add-numbered-heading-floating-box-adjust-margins.cs) | Add Numbered Heading in Floating Box and Adjust Page Margins | `Document`, `Page`, `MarginInfo` | The example loads an existing PDF, updates the page margins, creates a numbered heading using a T... |
| [add-numbered-heading-floating-box](./add-numbered-heading-floating-box.cs) | Add Numbered Heading Inside a Floating Box Matching Page Mar... | `Document`, `Page`, `MarginInfo` | Loads an existing PDF, creates a floating box that fits within the current page margins, inserts ... |
| [add-numbered-heading-floating-box__v2](./add-numbered-heading-floating-box__v2.cs) | Add Numbered Heading Inside a Floating Box to PDF | `Document`, `Page`, `FloatingBox` | Shows how to create a PDF, place a floating box at an absolute position, add a heading with Arabi... |
| [add-numbered-heading-to-pdf](./add-numbered-heading-to-pdf.cs) | Add Numbered Heading to PDF with Custom Margins | `Document`, `MarginInfo`, `Heading` | Loads an existing PDF, sets page margins, creates a level‑1 heading with Arabic numbering, applie... |
| [add-numbered-heading-to-pdf__v2](./add-numbered-heading-to-pdf__v2.cs) | Add Numbered Heading to PDF | `Document`, `Page`, `Heading` | Loads an existing PDF, creates a level‑1 Heading with Roman numeral numbering, inserts it at the ... |
| [add-numbered-headings-to-pdf](./add-numbered-headings-to-pdf.cs) | Add Numbered Headings to a PDF Document | `Document`, `Page`, `Heading` | Demonstrates how to create a PDF, set its page size, add Heading objects with different Numbering... |
| [add-numbered-headings-with-floating-box](./add-numbered-headings-with-floating-box.cs) | Add Numbered Headings and Floating Box to PDF | `Document`, `Page`, `Heading` | The example creates a PDF document, adds a level‑1 auto‑numbered heading directly on the page, th... |
| [add-numbered-headings-with-uniform-margins](./add-numbered-headings-with-uniform-margins.cs) | Add Numbered Headings with Uniform Margins to PDF | `Document`, `MarginInfo`, `Heading` | Loads an existing PDF, applies the same margin on all sides, inserts two auto‑numbered headings u... |
| [add-table-of-contents-page-to-pdf](./add-table-of-contents-page-to-pdf.cs) | Add Table of Contents Page to PDF | `Document`, `Page`, `TocInfo` | Demonstrates inserting a blank page at the beginning of a PDF, configuring TocInfo for a Table of... |
| [add-toc-with-custom-title-to-pdf](./add-toc-with-custom-title-to-pdf.cs) | Add Table of Contents with Custom Title to PDF | `Document`, `Page`, `TextFragment` | Loads an existing PDF, inserts a new first page, configures a TocInfo object with a custom title ... |
| [adjust-pdf-margins-add-numbered-heading](./adjust-pdf-margins-add-numbered-heading.cs) | Adjust PDF Margins and Add Numbered Heading | `Document`, `Page`, `MarginInfo` | Demonstrates how to set custom left, right, top, and bottom margins for all pages of a PDF, then ... |
| [create-custom-toc-with-prefix](./create-custom-toc-with-prefix.cs) | Create Custom Table of Contents with Prefix and No Page Numb... | `Document`, `Page`, `TextFragment` | Demonstrates how to insert a manual Table of Contents page into an existing PDF, add entries with... |
| [create-heading-with-numbering-floating-box](./create-heading-with-numbering-floating-box.cs) | Create Heading with Numbering in a Floating Box and Set Page... | `Document`, `Page`, `MarginInfo` | Shows how to set page margins, add a floating box, insert a level‑1 heading with automatic Arabic... |
| [create-numbered-headings-pdf](./create-numbered-headings-pdf.cs) | Create Numbered Headings in a PDF | `Document`, `Page`, `Heading` | Shows how to add level‑1 headings with automatic Arabic numbering to a PDF document using Aspose.... |
| [create-pdf-custom-page-size-numbered-headings](./create-pdf-custom-page-size-numbered-headings.cs) | Create PDF with Custom Page Size and Numbered Headings | `Document`, `Page`, `Heading` | Demonstrates how to create a PDF, set custom page dimensions, add headings with different numberi... |
| [create-pdf-floating-box-numbered-heading](./create-pdf-floating-box-numbered-heading.cs) | Create PDF with Floating Box and Numbered Heading | `Document`, `Page`, `FloatingBox` | The example creates a PDF document, adds an absolute positioned floating box with internal margin... |
| [create-pdf-heading-floating-box](./create-pdf-heading-floating-box.cs) | Create PDF with Heading and Margin-Aligned Floating Box | `Document`, `Page`, `MarginInfo` | Demonstrates how to generate a PDF, set uniform page margins, add an automatically numbered headi... |
| [create-pdf-numbered-headings-margins](./create-pdf-numbered-headings-margins.cs) | Create PDF with Numbered Headings and Custom Margins | `Document`, `MarginInfo`, `Page` | Demonstrates how to create a PDF, set page margins, and add three headings each using a different... |
| [create-pdf-uniform-margins-floating-box](./create-pdf-uniform-margins-floating-box.cs) | Create PDF with Uniform Margins and Heading in Floating Box | `Document`, `Page`, `MarginInfo` | Demonstrates creating a PDF, applying the same margins to all pages, adding a heading inside an a... |
| [create-pdf-uniform-margins-heading](./create-pdf-uniform-margins-heading.cs) | Create PDF with Uniform Margins and Heading | `Document`, `MarginInfo`, `Page` | Demonstrates how to create a PDF document, set uniform page margins, add a heading using a TextFr... |
| [create-pdf-with-custom-heading-numbering](./create-pdf-with-custom-heading-numbering.cs) | Create PDF with Custom Heading Numbering Styles | `Document`, `MarginInfo`, `Page` | Shows how to set page margins, add headings with different NumberingStyle values (decimal, upper‑... |
| [create-pdf-with-heading-and-margins](./create-pdf-with-heading-and-margins.cs) | Create PDF with Heading and Custom Margins | `Document`, `MarginInfo`, `Page` | Shows how to create a PDF document, set page margins, add a centered bold heading using a TextFra... |
| [create-pdf-with-headings-numbering](./create-pdf-with-headings-numbering.cs) | Create PDF with Headings and Custom Numbering Styles | `Document`, `Page`, `Heading` | Demonstrates how to instantiate an Aspose.Pdf.Document, set left and right margins, add headings ... |
| [create-pdf-with-margins-and-numbered-heading](./create-pdf-with-margins-and-numbered-heading.cs) | Create PDF with Margins and Numbered Heading | `Document`, `MarginInfo`, `Page` | Demonstrates how to create a PDF, set left and right margins, add a level‑1 heading with automati... |
| [custom-page-size-margins-roman-heading](./custom-page-size-margins-roman-heading.cs) | Create PDF with Custom Page Size, Margins and Roman Numeral ... | `Document`, `Page`, `PageInfo` | Demonstrates how to set a custom page size and margins, add a level‑1 heading with automatic Roma... |
| [custom-page-size-numbered-heading](./custom-page-size-numbered-heading.cs) | Create PDF with Custom Page Size and Numbered Heading | `Document`, `Page`, `Heading` | Demonstrates how to create a PDF, set custom page dimensions, add a level‑1 heading with automati... |
| [custom-page-size-numbered-headings-floating-box](./custom-page-size-numbered-headings-floating-box.cs) | Custom Page Size with Numbered Headings and Floating Box | `Document`, `SetPageSize`, `Heading` | The example creates a PDF with a custom page size, adds a level‑1 heading using Arabic numeral nu... |
| ... | | | *and 9 more files* |

## Category Statistics
- Total examples: 39

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Document`
- `Aspose.Pdf.FloatingBox`
- `Aspose.Pdf.Heading`
- `Aspose.Pdf.MarginInfo`
- `Aspose.Pdf.NumberingStyle`
- `Aspose.Pdf.Page`
- `Aspose.Pdf.PageInfo`
- `Aspose.Pdf.Text.TextFragment`
- `Aspose.Pdf.Text.TextSegment`

### Rules
- To set up a PDF with specific dimensions and margins: instantiate {doc}=Aspose.Pdf.Document, assign {doc}.PageInfo.Width, {doc}.PageInfo.Height, and {doc}.PageInfo.Margin (using Aspose.Pdf.MarginInfo), then add a {page}=Aspose.Pdf.Page via {doc}.Pages.Add() and repeat the size/margin settings on {page}.PageInfo.
- To host headings inside a floating container: create {floating_box}=Aspose.Pdf.FloatingBox, set its Margin to match the page margins, add it to {page}.Paragraphs, then add Heading objects to {floating_box}.Paragraphs.
- To create a numbered heading: instantiate {heading}=Aspose.Pdf.Heading(level), set IsInList = true, optionally set StartNumber = {int}, assign Style = Aspose.Pdf.NumberingStyle.{enum_value}, enable IsAutoSequence = true, set Text = {string_literal}, and add the heading to a paragraph collection.

### Warnings
- The TextFragment and TextSegment objects are created but never used; they are unnecessary for the demonstrated functionality.
- Page size and margin values are hard‑coded; a more generic solution would parameterize these values.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for headings patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-03 | Run: `20261203_184059_56031c`
<!-- AUTOGENERATED:END -->
