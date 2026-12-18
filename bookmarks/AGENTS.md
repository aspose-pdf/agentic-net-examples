---
name: bookmarks
description: C# examples for bookmarks using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - bookmarks

> **Bookmarks** in PDF using C# / .NET -- **34** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **bookmarks** category.
This folder contains standalone C# examples for bookmarks operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **bookmarks**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (34/34 files) ← category-specific
- `using Aspose.Pdf.Annotations;` (21/34 files) ← category-specific
- `using Aspose.Pdf.LogicalStructure;` (2/34 files)
- `using Aspose.Pdf.Tagged;` (2/34 files)
- `using System;` (34/34 files)
- `using System.IO;` (34/34 files)
- `using System.Collections.Generic;` (6/34 files)
- `using System.Text.Json;` (1/34 files)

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
| [add-chapter-one-bookmark-to-pdf](./add-chapter-one-bookmark-to-pdf.cs) | Add Top-Level Bookmark to PDF | `Document`, `OutlineItemCollection`, `GoToAction` | Demonstrates loading a PDF with Aspose.Pdf, creating a top‑level bookmark that links to a specifi... |
| [add-child-bookmark-to-pdf-outline](./add-child-bookmark-to-pdf-outline.cs) | Add Subsection Header to a Tagged PDF | `Document`, `ITaggedContent`, `HeaderElement` | Loads a PDF, verifies it is tagged, finds the "Chapter Three" header, creates a new subsection he... |
| [add-child-bookmark-to-pdf](./add-child-bookmark-to-pdf.cs) | Add Child Bookmark to PDF Outline | `Document`, `OutlineItemCollection`, `GoToAction` | Demonstrates loading a PDF, locating an existing bookmark, and adding a new child bookmark that p... |
| [add-delete-top-level-bookmark](./add-delete-top-level-bookmark.cs) | Add and Delete a Top-Level PDF Bookmark | `Document`, `OutlineItemCollection`, `XYZExplicitDestination` | Loads a PDF, creates a top‑level bookmark named "Legal" on page 70 with the Open flag set, then r... |
| [add-expanded-child-bookmark-under-introduction](./add-expanded-child-bookmark-under-introduction.cs) | Add Child Bookmark and Expand It in PDF | `Document`, `OutlineCollection`, `OutlineItemCollection` | Loads a PDF, finds the "Introduction" bookmark, adds a child bookmark named "Note" with a GoTo ac... |
| [add-figure-bookmark-under-appendix-a](./add-figure-bookmark-under-appendix-a.cs) | Add Figure Bookmark under Appendix A in PDF | `Document`, `OutlineItemCollection`, `XYZExplicitDestination` | Loads a PDF, ensures it has at least 23 pages, creates (or finds) a parent bookmark "Appendix A" ... |
| [add-glossary-bookmark-to-pdf](./add-glossary-bookmark-to-pdf.cs) | Add Glossary Bookmark to PDF | `Document`, `OutlineItemCollection`, `GoToAction` | Demonstrates how to load a PDF, create a top‑level bookmark that points to a specific page, set i... |
| [add-parent-child-bookmarks-to-pdf](./add-parent-child-bookmarks-to-pdf.cs) | Create Parent and Child Bookmarks in PDF | `Document`, `OutlineItemCollection`, `GoToAction` | Loads a PDF, adds a parent bookmark "Index" on page 50 and a child bookmark "A-Z" on page 51, the... |
| [add-top-level-bookmark-export-outline](./add-top-level-bookmark-export-outline.cs) | Add Bookmark to PDF and Export Outline Hierarchy | `Document`, `OutlineItemCollection`, `FitExplicitDestination` | The example loads a PDF, creates a top‑level bookmark titled "Abstract" on page 2, saves the modi... |
| [add-top-level-bookmark-to-pdf](./add-top-level-bookmark-to-pdf.cs) | Add Introduction Bookmark to PDF | `Document`, `OutlineItemCollection`, `FitExplicitDestination` | Demonstrates how to load a PDF, create a top‑level bookmark titled "Introduction" that points to ... |
| [add-top-level-bookmark-to-pdf__v2](./add-top-level-bookmark-to-pdf__v2.cs) | Add Top-Level Bookmark to PDF | `Document`, `OutlineItemCollection`, `FitExplicitDestination` | Loads a PDF, verifies it has at least 60 pages, creates a top‑level bookmark titled "Chapter Thre... |
| [add-top-level-bookmark-to-pdf__v3](./add-top-level-bookmark-to-pdf__v3.cs) | Add Top-Level Bookmark to PDF | `Document`, `OutlineItemCollection`, `FitExplicitDestination` | Demonstrates loading a PDF, creating a top‑level bookmark named "Cover" that points to page 1, an... |
| [add-top-level-bookmarks-to-pdf](./add-top-level-bookmarks-to-pdf.cs) | Add Top-Level Bookmarks to PDF | `Document`, `OutlineItemCollection`, `GoToAction` | Demonstrates loading a PDF, creating top‑level bookmarks that navigate to specific pages, and sav... |
| [add-update-top-level-bookmark](./add-update-top-level-bookmark.cs) | Add and Update Top-Level Bookmark in PDF | `Document`, `OutlineItemCollection`, `XYZExplicitDestination` | Demonstrates loading a PDF, creating a top‑level bookmark that points to page 1, updating its tit... |
| [count-pdf-bookmarks](./count-pdf-bookmarks.cs) | Count PDF Bookmarks and Save Total | `Document`, `Outlines`, `OutlineCollection` | Loads a PDF, recursively counts all bookmarks (outlines) and writes the total number to a text fi... |
| [count-top-level-bookmarks](./count-top-level-bookmarks.cs) | Count Top-Level Bookmarks in a PDF | `Document`, `OutlineCollection` | Loads a PDF file, retrieves the number of top‑level bookmarks (outlines), and writes the count to... |
| [delete-add-pdf-bookmark](./delete-add-pdf-bookmark.cs) | Delete and Add Top-Level PDF Bookmark | `Document`, `OutlineItemCollection`, `GoToAction` | Demonstrates how to load a PDF, remove an existing bookmark, create a new top‑level bookmark that... |
| [delete-pdf-bookmark-by-title](./delete-pdf-bookmark-by-title.cs) | Delete a PDF Bookmark by Title | `Document`, `Outlines`, `Delete` | Shows how to load a PDF, remove a bookmark (outline) with a specific title using Aspose.Pdf, and ... |
| [expand-all-bookmarks](./expand-all-bookmarks.cs) | Expand All PDF Bookmarks | `Document`, `Outlines`, `OutlineItemCollection` | Loads a PDF file, sets the Open property of every bookmark (outline item) to true, and saves the ... |
| [export-pdf-bookmarks-to-json__v2](./export-pdf-bookmarks-to-json__v2.cs) | Extract PDF Bookmarks to JSON | `Document`, `OutlineItemCollection`, `IAppointment` | Loads a PDF, walks through all outline items (bookmarks), captures each bookmark's title and its ... |
| [extract-child-bookmarks](./extract-child-bookmarks.cs) | Extract Child Bookmarks of a Specific Parent Bookmark | `Document`, `OutlineItemCollection`, `Outlines` | Loads a PDF, finds the bookmark titled "Introduction" and writes the titles of its direct child b... |
| [extract-pdf-bookmark-titles](./extract-pdf-bookmark-titles.cs) | Export PDF Bookmark Titles to Text File | `Document`, `Outlines`, `OutlineCollection` | Loads a PDF document, recursively traverses its outline (bookmark) collection, and writes each bo... |
| [extract-top-level-bookmark-page-numbers](./extract-top-level-bookmark-page-numbers.cs) | Extract Top-Level Bookmark Page Numbers from PDF | `Document`, `OutlineItemCollection`, `XYZExplicitDestination` | Loads a PDF, iterates its top‑level bookmarks, retrieves each bookmark's destination page number,... |
| [open-child-bookmarks-under-chapter-one](./open-child-bookmarks-under-chapter-one.cs) | Open Child Bookmarks Under a Specific Outline | `Document`, `OutlineCollection`, `OutlineItemCollection` | Loads a PDF, finds the bookmark titled "Chapter One", sets the Open property of all its direct ch... |
| [remove-all-bookmarks-from-pdf__v2](./remove-all-bookmarks-from-pdf__v2.cs) | Remove All Bookmarks from a PDF | `Document`, `Outlines`, `Count` | Shows how to load a PDF with Aspose.Pdf, iterate through its outline collection to delete every b... |
| [rename-child-bookmark-pdf](./rename-child-bookmark-pdf.cs) | Rename Child Bookmark in PDF | `Document`, `Outlines`, `OutlineItemCollection` | Demonstrates loading a PDF, locating a top‑level bookmark and its child, renaming the child bookm... |
| [replace-bookmark-add-child](./replace-bookmark-add-child.cs) | Replace Bookmark and Add Child Bookmark in PDF | `Document`, `OutlineItemCollection`, `XYZExplicitDestination` | Demonstrates how to locate and remove an existing PDF bookmark, create a parent bookmark if neede... |
| [reset-pdf-bookmarks-add-new-bookmark](./reset-pdf-bookmarks-add-new-bookmark.cs) | Reset PDF Bookmarks and Add a New Top-Level Bookmark | `Document`, `Outlines`, `OutlineItemCollection` | Loads a PDF, clears all existing bookmarks, creates a new top-level bookmark named "New Start" on... |
| [retrieve-bookmark-destination-page-number](./retrieve-bookmark-destination-page-number.cs) | Retrieve Bookmark Destination Page Number and Save to Text F... | `Document`, `OutlineItemCollection`, `GoToAction` | Loads a PDF, finds the page number that a specific bookmark points to, and writes that number to ... |
| [retrieve-child-bookmark-count](./retrieve-child-bookmark-count.cs) | Count Child Bookmarks Under a Specific Outline | `Document`, `OutlineItemCollection`, `Outlines` | Loads a PDF, locates the bookmark titled "Chapter One", counts its child bookmarks, and writes th... |
| ... | | | *and 4 more files* |

## Category Statistics
- Total examples: 34

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Annotations.GoToAction`
- `Aspose.Pdf.Annotations.XYZExplicitDestination`
- `Aspose.Pdf.Bookmark`
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Document.Outlines`
- `Aspose.Pdf.Document.Save`
- `Aspose.Pdf.Facades.PdfBookmarkEditor`
- `Aspose.Pdf.OutlineCollection`
- `Aspose.Pdf.OutlineCollection.Delete`
- `Aspose.Pdf.OutlineItemCollection`
- `Aspose.Pdf.Page`
- `Aspose.Pdf.PageMode`
- `Document.Outlines`
- `Document.Save`
- `OutlineItemCollection.Add`

### Rules
- Load a PDF by creating a new {doc} = new Document({input_pdf});
- Iterate over the bookmark collection via foreach (OutlineItemCollection {outline_item} in {doc}.Outlines) to access each bookmark.
- Read bookmark attributes like {outline_item}.Title (string), {outline_item}.Italic (bool), {outline_item}.Bold (bool) and {outline_item}.Color (Color) without modifying the document.
- Create an OutlineItemCollection with the parent collection {doc}.Outlines, set its Title, Italic, and Bold properties, assign its Action to a new GoToAction({page}), and add it to {doc}.Outlines.
- Obtain the destination page for a bookmark via {doc}.Pages[{int}] (1‑based index) and pass it to the GoToAction constructor.

### Warnings
- The example only traverses top‑level bookmarks; nested bookmarks require recursive traversal of OutlineItemCollection.SubItems.
- The exact type name for the outline collection may be Aspose.Pdf.OutlineCollection, but only OutlineItemCollection is explicitly referenced.
- Aspose.Pdf.Pages collection uses 1‑based indexing; ensure the page number is valid for the document.
- PdfBookmarkEditor belongs to the Aspose.Pdf.Facades namespace, which may be deprecated in future releases; consider using the Document class API for bookmark manipulation.
- CreateBookmarks overwrites existing bookmarks if a bookmark with the same title already exists; ensure uniqueness if required.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for bookmarks patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-18 | Run: `20261218_041517_b74e8a`
<!-- AUTOGENERATED:END -->
