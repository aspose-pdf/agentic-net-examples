---
name: vector-graphics
description: C# examples for vector-graphics using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - vector-graphics

> **Vector graphics** in PDF using C# / .NET -- **35** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **vector-graphics** category.
This folder contains standalone C# examples for vector-graphics operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **vector-graphics**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (35/35 files) ← category-specific
- `using Aspose.Pdf.Vector;` (23/35 files) ← category-specific
- `using Aspose.Pdf.Operators;` (7/35 files)
- `using Aspose.Pdf.Drawing;` (5/35 files)
- `using Aspose.Pdf.Text;` (1/35 files)
- `using System;` (35/35 files)
- `using System.IO;` (35/35 files)
- `using System.Collections.Generic;` (2/35 files)
- `using System.Reflection;` (2/35 files)
- `using System.Drawing.Imaging;` (1/35 files)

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
| [copy-graphics-page-11-to-12](./copy-graphics-page-11-to-12.cs) | Copy Graphics from Page 11 to Page 12 | `Document`, `Page`, `Operator` | Demonstrates loading a PDF, extracting the drawing operators from page 11 and appending them to p... |
| [copy-graphics-page-29-to-30](./copy-graphics-page-29-to-30.cs) | Copy Graphics from One PDF Page to Another | `Document`, `Page`, `Operator` | Demonstrates loading a PDF, extracting the graphic operators from page 29 and adding them to page... |
| [copy-graphics-page-to-page](./copy-graphics-page-to-page.cs) | Copy Graphics from One PDF Page to Another | `Document`, `Page`, `Operator` | Demonstrates loading a PDF, extracting the drawing operators from page 22 and appending them to p... |
| [copy-page-graphics-to-another-page](./copy-page-graphics-to-another-page.cs) | Copy Page Graphics to Another PDF Page | `Document`, `Page`, `Operator` | Demonstrates loading a PDF, extracting all content operators (graphics, images, text) from page 3... |
| [copy-page-graphics-to-another-page__v2](./copy-page-graphics-to-another-page__v2.cs) | Copy Graphics Operators from One PDF Page to Another | `Document`, `Page`, `Operator` | Shows how to load a PDF, extract the drawing operators from page 46 and add them to page 47 using... |
| [copy-vector-graphics-page-32-to-33](./copy-vector-graphics-page-32-to-33.cs) | Copy Vector Graphics from Page 32 to Page 33 | `Document`, `Page`, `XForm` | Demonstrates how to absorb vector graphics (XForm objects) from one PDF page and add them to anot... |
| [copy-vector-graphics-page-7-to-page-8](./copy-vector-graphics-page-7-to-page-8.cs) | Copy Vector Graphics from Page 7 to Page 8 | `Document`, `GraphicsAbsorber`, `AddOnPage` | Shows how to use Aspose.Pdf's GraphicsAbsorber to extract vector graphics from a specific page an... |
| [copy-vector-graphics-page-to-page](./copy-vector-graphics-page-to-page.cs) | Copy Vector Graphics from One PDF Page to Another | `Document`, `Page`, `GraphicsAbsorber` | Demonstrates how to extract vector graphics from page 37 of a PDF using GraphicsAbsorber and add ... |
| [copy-vector-graphics-page-to-page__v2](./copy-vector-graphics-page-to-page__v2.cs) | Copy Vector Graphics from One PDF Page to Another | `Document`, `Page`, `GraphicsAbsorber` | Shows how to extract vector graphics from a source page using GraphicsAbsorber and add each graph... |
| [copy-vector-graphics-page-to-page__v3](./copy-vector-graphics-page-to-page__v3.cs) | Copy Vector Graphics from One PDF Page to Another | `Document`, `Page`, `PageCollection` | Loads a PDF, extracts all graphics operators from page 20 and adds them to page 21, then saves th... |
| [copy-vector-graphics-page-to-page__v4](./copy-vector-graphics-page-to-page__v4.cs) | Copy Vector Graphics from One PDF Page to Another | `Document`, `Page`, `GraphicsAbsorber` | Demonstrates how to extract all vector graphics from page 27 of a PDF using GraphicsAbsorber and ... |
| [delete-graphics-rectangle-pdf-page](./delete-graphics-rectangle-pdf-page.cs) | Delete Graphics Within a Rectangle on a PDF Page | `Document`, `Page`, `GraphicsAbsorber` | Demonstrates how to load a PDF, absorb all vector graphics on page 25, identify those intersectin... |
| [delete-vector-graphics-from-pdf-page](./delete-vector-graphics-from-pdf-page.cs) | Delete Vector Graphics from a PDF Page | `Document`, `Page`, `GraphicsAbsorber` | Demonstrates how to use GraphicsAbsorber to collect vector graphic elements from a specific page ... |
| [delete-vector-graphics-rectangle-pdf](./delete-vector-graphics-rectangle-pdf.cs) | Delete Vector Graphics Within a Rectangle on a PDF Page | `Document`, `Page`, `Rectangle` | The example loads a PDF, uses GraphicsAbsorber to collect vector graphics on page 43, selects tho... |
| [load-pdf-absorb-graphics-from-page-13-move-each-gr...](./load-pdf-absorb-graphics-from-page-13-move-each-graphic-to-coordinates-100-200-by-setting-element.position-then-save.cs) | Load Pdf Absorb Graphics From Page 13 Move Each Graphic To C... |  | Load Pdf Absorb Graphics From Page 13 Move Each Graphic To Coordinates 100 200 By Setting Element... |
| [move-first-vector-graphic-left](./move-first-vector-graphic-left.cs) | Move First Vector Graphic Left on PDF Page | `Document`, `Page`, `GraphicsAbsorber` | Demonstrates loading a PDF, using GraphicsAbsorber to capture vector graphics from page 6, shifti... |
| [move-graphics-on-pdf-page-34](./move-graphics-on-pdf-page-34.cs) | Move Graphics on PDF Page 34 | `Document`, `Page`, `GraphicsAbsorber` | Demonstrates loading a PDF, using GraphicsAbsorber to capture vector graphics from a specific pag... |
| [move-graphics-to-x-300](./move-graphics-to-x-300.cs) | Move Graphics on PDF Page to X = 300 | `Document`, `Page`, `Operator` | Loads a PDF, finds transformation matrix operators on page 24, changes the X translation to 300 w... |
| [move-vector-graphics-on-pdf-page](./move-vector-graphics-on-pdf-page.cs) | Move Vector Graphics on PDF Page | `Document`, `GraphicsAbsorber`, `Point` | Loads a PDF, extracts all vector graphic elements from page 2 using GraphicsAbsorber, shifts each... |
| [move-vector-graphics-to-new-position](./move-vector-graphics-to-new-position.cs) | Move Vector Graphics to New Position on PDF Page | `Document`, `Page`, `GraphicsAbsorber` | Shows how to load a PDF, absorb all vector graphic elements from page 36 using GraphicsAbsorber, ... |
| [move-vector-graphics-upward](./move-vector-graphics-upward.cs) | Move Vector Graphics Upward on a PDF Page | `Document`, `Page`, `Contents` | Shows how to shift vector‑graphic coordinates on page 42 of a PDF upward by 5 points using low‑le... |
| [remove-graphics-in-rectangle-from-pdf-page](./remove-graphics-in-rectangle-from-pdf-page.cs) | Delete Vector Graphics Within a Specified Rectangle on a PDF... | `Document`, `Page`, `Rectangle` | Shows how to load a PDF, absorb vector graphics from page 4, select those intersecting a given re... |
| [remove-graphics-in-rectangle-from-pdf-page__v2](./remove-graphics-in-rectangle-from-pdf-page__v2.cs) | Remove Vector Graphics Inside a Rectangle on a PDF Page | `Document`, `Page`, `Rectangle` | Loads a PDF, iterates over vector shapes on page 42, and deletes any shapes that are completely c... |
| [remove-graphics-inside-rectangle-page-14](./remove-graphics-inside-rectangle-page-14.cs) | Remove Vector Graphics Inside a Rectangle on PDF Page | `Document`, `Page`, `GraphicsAbsorber` | Demonstrates loading a PDF with Aspose.Pdf, absorbing vector graphic elements from page 14, remov... |
| [remove-graphics-inside-rectangle-page-35](./remove-graphics-inside-rectangle-page-35.cs) | Remove Graphics Inside a Rectangle from a Specific PDF Page | `Document`, `Page`, `GraphicsAbsorber` | Demonstrates how to absorb graphic elements on page 35 of a PDF, select those fully within a 0‑30... |
| [remove-graphics-rectangle-from-pdf-page](./remove-graphics-rectangle-from-pdf-page.cs) | Remove Graphics Within a Rectangle from a PDF Page | `Document`, `GraphicsAbsorber`, `Visit` | Demonstrates loading a PDF, using a GraphicsAbsorber to capture vector graphics on a specific pag... |
| [remove-images-in-rectangle-from-pdf-page](./remove-images-in-rectangle-from-pdf-page.cs) | Remove Images Inside a Rectangle from a PDF Page | `Document`, `Page`, `Rectangle` | The example loads a PDF, scans page 3 for image objects that are completely inside a defined rect... |
| [remove-intersecting-vector-graphics-page-45](./remove-intersecting-vector-graphics-page-45.cs) | Remove Vector Graphics Intersecting a Rectangle on Page 45 | `Document`, `Page`, `GraphicsAbsorber` | Loads a PDF, uses GraphicsAbsorber to collect vector graphic elements from page 45, removes any g... |
| [remove-vector-graphics-rectangle-pdf](./remove-vector-graphics-rectangle-pdf.cs) | Remove Vector Graphics Inside a Specified Rectangle | `Document`, `Page`, `GraphicsAbsorber` | Demonstrates loading a PDF, using GraphicsAbsorber to collect vector graphic elements on page 16,... |
| [remove-vector-graphics-rectangle](./remove-vector-graphics-rectangle.cs) | Remove Vector Graphics Within a Rectangle on a PDF Page | `Document`, `Page`, `GraphicsAbsorber` | Shows how to load a PDF, absorb vector graphics on page 31, delete the graphics that intersect a ... |
| ... | | | *and 5 more files* |

## Category Statistics
- Total examples: 35

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Vector.GraphicElement`
- `Aspose.Pdf.Vector.GraphicElement.AddOnPage`
- `Aspose.Pdf.Vector.GraphicElement.Dispose`
- `Aspose.Pdf.Vector.GraphicElement.Matrix`
- `Aspose.Pdf.Vector.GraphicElement.Operators`
- `Aspose.Pdf.Vector.GraphicElement.Parent`
- `Aspose.Pdf.Vector.GraphicElement.Position`
- `Aspose.Pdf.Vector.GraphicElement.Rectangle`
- `Aspose.Pdf.Vector.GraphicElement.Remove`
- `Aspose.Pdf.Vector.GraphicElement.SaveToSvg`
- `Aspose.Pdf.Vector.GraphicElement.SourcePage`
- `Aspose.Pdf.Vector.GraphicElementCollection`
- `Aspose.Pdf.Vector.GraphicElementCollection.Add`
- `Aspose.Pdf.Vector.GraphicElementCollection.Clear`
- `Aspose.Pdf.Vector.GraphicElementCollection.Contains`

### Rules
- Create GraphicsAbsorber with parameterless constructor: new GraphicsAbsorber().
- To extract Graphics: create GraphicsAbsorber, call page.Accept(absorber) or document.Pages.Accept(absorber), then access absorber results.
- GraphicsAbsorber implements IDisposable — wrap in a using block for deterministic cleanup.
- Create GraphicElementCollection with parameterless constructor: new GraphicElementCollection().
- Use GraphicElementCollection.Add() to insert items into the collection.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for vector-graphics patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Run: `20261209_073018_859b2c`
<!-- AUTOGENERATED:END -->
