---
name: merging
description: C# examples for merging using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - merging

> **Merging** in PDF using C# / .NET -- **13** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **merging** category.
This folder contains standalone C# examples for merging operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **merging**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (13/13 files) ← category-specific
- `using Aspose.Pdf.Annotations;` (3/13 files)
- `using Aspose.Pdf.Text;` (3/13 files)
- `using Aspose.Pdf.LogicalStructure;` (2/13 files)
- `using Aspose.Pdf.Tagged;` (2/13 files)
- `using System;` (13/13 files)
- `using System.IO;` (13/13 files)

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
| [add-span-to-tagged-pdf](./add-span-to-tagged-pdf.cs) | Add Span Element to Tagged PDF | `Document`, `ITaggedContent`, `StructureElement` | Demonstrates loading a PDF, accessing its tagged content, creating a Span element, appending it t... |
| [create-tagged-pdf-with-span](./create-tagged-pdf-with-span.cs) | Create Tagged PDF with Span Element | `Document`, `ITaggedContent`, `SetLanguage` | Demonstrates how to generate a PDF with tagged content, create a Span element, and append it to t... |
| [merge-multiple-pdfs](./merge-multiple-pdfs.cs) | Merge Multiple PDFs into a Single Document | `Document`, `Pages`, `Add` | Shows how to load three PDF files, append their pages to a target document using Aspose.Pdf, and ... |
| [merge-pdfs-add-date-stamp](./merge-pdfs-add-date-stamp.cs) | Merge PDFs and Add Date Stamp | `Document`, `Add`, `TextStamp` | Shows how to merge two PDF documents using Document.Pages.Add, apply a formatted text stamp with ... |
| [merge-pdfs-add-full-page-link](./merge-pdfs-add-full-page-link.cs) | Merge PDFs and Add Full-Page Link to Last Page | `Document`, `Add`, `Page` | Shows how to merge two PDF documents using Aspose.Pdf, create a link annotation that covers the e... |
| [merge-pdfs-add-local-link](./merge-pdfs-add-local-link.cs) | Merge PDFs and Add Local Page Link | `Document`, `Page`, `LinkAnnotation` | Shows how to merge two PDF files and create a clickable link on the first page that jumps to the ... |
| [merge-pdfs-add-page-count-stamp](./merge-pdfs-add-page-count-stamp.cs) | Merge PDFs and Add Total Page Count Stamp | `Document`, `Add`, `TextStamp` | Demonstrates how to merge two PDF documents, calculate the combined page count, and place a text ... |
| [merge-pdfs-add-source-stamp](./merge-pdfs-add-source-stamp.cs) | Merge PDFs and Add Source File Stamp | `Document`, `Add`, `TextStamp` | Shows how to merge two PDF documents with Aspose.Pdf, place a text stamp on the first page that d... |
| [merge-pdfs-add-text-stamp__v3](./merge-pdfs-add-text-stamp__v3.cs) | Merge PDFs and Add Text Stamp to First Page | `Document`, `Add`, `TextStamp` | Demonstrates loading two PDF files, merging them by appending pages, adding a centered text stamp... |
| [merge-pdfs-insert-blank-page](./merge-pdfs-insert-blank-page.cs) | Merge PDFs and Insert a Blank Page After Page Five | `Document`, `Pages`, `Add` | Demonstrates loading two PDF files, merging them into one document, inserting a blank page after ... |
| [merge-pdfs-insert-blank-page__v2](./merge-pdfs-insert-blank-page__v2.cs) | Merge PDFs and Insert Blank Page Before Last Page | `Document`, `Add`, `Insert` | Demonstrates how to merge two PDF documents using Aspose.Pdf, insert a blank page before the fina... |
| [merge-pdfs-with-blank-pages](./merge-pdfs-with-blank-pages.cs) | Merge PDFs and Insert Blank Pages | `Document`, `PageCollection`, `Add` | Demonstrates how to merge three PDF files into a single document using Aspose.Pdf, inserting a bl... |
| [merge-two-pdfs-with-aspose-pdf](./merge-two-pdfs-with-aspose-pdf.cs) | Merge Two PDFs with Aspose.Pdf | `Document`, `Pages`, `Add` | Demonstrates loading two PDF files, appending the pages of the second document to the first using... |

## Category Statistics
- Total examples: 13

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for merging patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-04 | Run: `20261204_191125_1289da`
<!-- AUTOGENERATED:END -->
