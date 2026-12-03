---
name: graphs
description: C# examples for graphs using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - graphs

> **Graphs** in PDF using C# / .NET -- **122** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **graphs** category.
This folder contains standalone C# examples for graphs operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **graphs**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (122/122 files) ← category-specific
- `using Aspose.Pdf.Drawing;` (122/122 files) ← category-specific
- `using Aspose.Pdf.Text;` (38/122 files)
- `using System;` (122/122 files)
- `using System.IO;` (33/122 files)
- `using System.Collections.Generic;` (1/122 files)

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
| [add-arc-to-pdf-graph](./add-arc-to-pdf-graph.cs) | Create an Arc Shape in a PDF | `Document`, `Page`, `Graph` | Shows how to generate a PDF, add a Graph, draw an Arc with specified center, radius, start and sw... |
| [add-arc-to-pdf](./add-arc-to-pdf.cs) | Create an Arc Shape in a PDF Document | `Document`, `Page`, `Graph` | Demonstrates how to generate a PDF, add a Graph, draw an Arc with a start angle of 45° and a swee... |
| [add-blue-circle-with-text-to-pdf](./add-blue-circle-with-text-to-pdf.cs) | Create a PDF with a Blue Circle and Text | `Document`, `Page`, `Graph` | The example creates a PDF document, draws a blue-filled circle using the Graph and Circle classes... |
| [add-blue-dashed-line-to-pdf-graph](./add-blue-dashed-line-to-pdf-graph.cs) | Add Blue Dashed Line to PDF Graph | `Document`, `Page`, `Graph` | The example creates a PDF document, adds a 300×250 graph, draws a blue line with a dash pattern o... |
| [add-bordered-graph-to-pdf](./add-bordered-graph-to-pdf.cs) | Add Bordered Graph to PDF | `Document`, `Page`, `BorderInfo` | Demonstrates how to create a PDF, insert a 400×400 graph with a black border, and save it as Bord... |
| [add-circle-green-border-yellow-fill](./add-circle-green-border-yellow-fill.cs) | Add Circle with Green Border and Yellow Fill to PDF | `Document`, `Page`, `Graph` | Loads an existing PDF, creates a Graph container, draws a circle with a green stroke and yellow f... |
| [add-circle-no-fill-to-pdf](./add-circle-no-fill-to-pdf.cs) | Add Circle Shape with No Fill to PDF | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, add a Graph container, draw a circle with a dark green border a... |
| [add-circle-to-pdf](./add-circle-to-pdf.cs) | Add Circle to PDF using Aspose.Pdf | `Document`, `Page`, `Graph` | Demonstrates how to draw a circle with a specific center and radius on a PDF page using Aspose.Pd... |
| [add-circle-with-border-to-pdf](./add-circle-with-border-to-pdf.cs) | Add Circle with Border to PDF | `Document`, `Page`, `Graph` | Demonstrates creating a PDF document, adding a Graph, drawing a Circle shape with a 120‑point rad... |
| [add-cyan-circle-to-pdf](./add-cyan-circle-to-pdf.cs) | Add a Cyan Circle to a PDF | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, draw a filled cyan circle using Aspose.Pdf.Drawing, and save th... |
| [add-dashed-lines-graph-pdf](./add-dashed-lines-graph-pdf.cs) | Create a Graph with Dashed Lines in PDF | `Document`, `Page`, `Graph` | Demonstrates how to add a sized graph with a border and two lines using custom dash patterns, the... |
| [add-diagonal-line-to-pdf](./add-diagonal-line-to-pdf.cs) | Add a Diagonal Line to a PDF Page | `Document`, `Page`, `Graph` | Shows how to open an existing PDF, draw a line from (50,50) to (350,350) using Aspose.Pdf.Drawing... |
| [add-gold-dashed-line-to-graph-pdf](./add-gold-dashed-line-to-graph-pdf.cs) | Add Gold Dashed Line to a 300×300 Graph in PDF | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, insert a 300 × 300 graph, draw a gold dashed line inside it, an... |
| [add-gold-filled-curve-no-border](./add-gold-filled-curve-no-border.cs) | Add Gold Filled Curve without Border to PDF | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, insert a 350×250 graph, and draw a gold‑filled Bézier curve wit... |
| [add-graph-border-blue-line-pdf](./add-graph-border-blue-line-pdf.cs) | Add Graph with Border and Blue Line to PDF | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, insert a 300×500 graph, apply a black border, draw a horizontal... |
| [add-green-dashed-line-to-pdf-graph](./add-green-dashed-line-to-pdf-graph.cs) | Add Green Dashed Line to PDF Graph | `Document`, `Page`, `Graph` | Creates a PDF document, adds a 400 × 250 graph, draws a green dashed line with a dash phase of 1,... |
| [add-lime-filled-arc-with-olive-border](./add-lime-filled-arc-with-olive-border.cs) | Add Lime-Filled Arc with Olive Border to PDF | `Document`, `Page`, `Graph` | Shows how to draw an arc shape with a lime fill and olive border using Aspose.Pdf and save the re... |
| [add-magenta-border-circle-to-pdf](./add-magenta-border-circle-to-pdf.cs) | Add a Magenta Border Circle to PDF | `Document`, `Page`, `Graph` | Shows how to load an existing PDF, create a Graph, add a Circle shape with a magenta stroke and t... |
| [add-magenta-curve-to-pdf-graph](./add-magenta-curve-to-pdf-graph.cs) | Add Magenta Curve to PDF Graph | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, insert a 300×300 graph, draw a magenta curve using custom coord... |
| [add-magenta-filled-curve-no-border](./add-magenta-filled-curve-no-border.cs) | Add Magenta Filled Curve without Border to a PDF Graph | `Document`, `Page`, `Graph` | Demonstrates how to create a 350×250 graph in a PDF, insert a magenta filled Bezier curve with no... |
| [add-maroon-dashed-line-to-pdf-graph](./add-maroon-dashed-line-to-pdf-graph.cs) | Add Maroon Dashed Line to PDF Graph | `Document`, `Page`, `Graph` | Creates a PDF, adds a 350 × 250 graph, draws a maroon line with a dash pattern and a phase offset... |
| [add-maroon-dashed-line-to-pdf-graph__v2](./add-maroon-dashed-line-to-pdf-graph__v2.cs) | Add Maroon Dashed Line to PDF Graph | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, add a 400×250 graph, draw a maroon horizontal line with a dash ... |
| [add-maroon-line-shape-to-pdf](./add-maroon-line-shape-to-pdf.cs) | Add Maroon Line Shape to PDF | `Document`, `Page`, `Graph` | Shows how to create a PDF document, add a Graph, draw a line shape with maroon color, and save th... |
| [add-navy-dashed-line-to-graph](./add-navy-dashed-line-to-graph.cs) | Add Navy Dashed Line to a 250×250 Graph | `Document`, `Page`, `Graph` | Demonstrates how to create a 250×250 graph, draw a navy line with a 23‑12 dash pattern, and save ... |
| [add-olive-dashed-line-to-pdf-graph](./add-olive-dashed-line-to-pdf-graph.cs) | Add Olive Dashed Line to a PDF Graph | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, add a 350×300 Graph container, draw an olive-colored line with ... |
| [add-pink-dashed-line-to-pdf-graph](./add-pink-dashed-line-to-pdf-graph.cs) | Add Pink Dashed Line to PDF Graph | `Document`, `Page`, `Graph` | This example shows how to create a PDF, add a 400×300 graph, draw a pink line with a 2‑4 dash pat... |
| [add-pink-filled-curve-gray-outline](./add-pink-filled-curve-gray-outline.cs) | Add Pink Filled Curve with Gray Outline to PDF | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, insert a graph of size 250 × 350 points, and draw a Bezier curv... |
| [add-positioned-orange-rectangle](./add-positioned-orange-rectangle.cs) | Add Positioned Orange Rectangle to PDF | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, place a Graph at specific coordinates, and draw a solid orange ... |
| [add-red-filled-curve-with-border](./add-red-filled-curve-with-border.cs) | Add Red Filled Curve with Border to PDF | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, insert a 500×400 graph, apply a black border, and draw a red fi... |
| [add-teal-dashed-line-to-pdf-graph](./add-teal-dashed-line-to-pdf-graph.cs) | Add Teal Dashed Line to a PDF Graph | `Document`, `Page`, `Graph` | Demonstrates how to create a PDF, add a 250×350 graph, draw a teal line with a dash pattern and p... |
| ... | | | *and 92 more files* |

## Category Statistics
- Total examples: 122

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.BorderInfo`
- `Aspose.Pdf.BorderSide`
- `Aspose.Pdf.Color`
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Drawing.Ellipse`
- `Aspose.Pdf.Drawing.Ellipse.Bottom`
- `Aspose.Pdf.Drawing.Ellipse.CheckBounds`
- `Aspose.Pdf.Drawing.Ellipse.Height`
- `Aspose.Pdf.Drawing.Ellipse.Left`
- `Aspose.Pdf.Drawing.Ellipse.Width`
- `Aspose.Pdf.Drawing.GradientAxialShading`
- `Aspose.Pdf.Drawing.GradientRadialShading`
- `Aspose.Pdf.Drawing.GradientRadialShading.End`
- `Aspose.Pdf.Drawing.GradientRadialShading.EndColor`
- `Aspose.Pdf.Drawing.GradientRadialShading.EndingRadius`

### Rules
- Create a {doc} (Aspose.Pdf.Document), add a {page} (Aspose.Pdf.Page) via doc.Pages.Add(), instantiate a Graph (Aspose.Pdf.Drawing.Graph) with width and height, and add it to page.Paragraphs.
- Instantiate a Line (Aspose.Pdf.Drawing.Line) with a float[] of coordinates, optionally set line.GraphInfo.DashArray = int[] and line.GraphInfo.DashPhase = int to define dash style, then add the line to graph.Shapes.
- Save the {doc} to a file path ({output_pdf}) using doc.Save().
- Create a {graph} (Aspose.Pdf.Drawing.Graph) with dimensions {float} width and {float} height, set IsChangePosition={bool}, position it using Left={float} and Top={float}, add a Rectangle shape (Aspose.Pdf.Drawing.Rectangle) at (0,0) with the same dimensions, set its fill and border color to {color}, assign Graph.ZIndex={int}, then add the Graph to {page}.Paragraphs.
- Set {page}.PageInfo.Margin.Left={float} and .Top={float} to zero (or desired offset) before placing Graph objects to ensure absolute positioning aligns with page coordinates.

### Warnings
- GraphInfo is accessed through the Line instance (line.GraphInfo); ensure the line object supports this property.
- DashArray expects an int[] where the pattern values represent dash and gap lengths; incorrect values may produce unexpected rendering.
- GraphInfo is accessed via the Rectangle.GraphInfo property; the exact type name may differ in newer library versions.
- Rectangle constructor uses integer parameters for coordinates and size; ensure correct units.
- GraphInfo may be null until the shape is added to a Graph; setting FillColor before adding is safe in this pattern.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for graphs patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-03 | Run: `20261203_130226_f23a0e`
<!-- AUTOGENERATED:END -->
