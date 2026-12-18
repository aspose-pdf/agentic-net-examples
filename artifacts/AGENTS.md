---
name: artifacts
description: C# examples for artifacts using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - artifacts

> **Artifacts** in PDF using C# / .NET -- **19** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **artifacts** category.
This folder contains standalone C# examples for artifacts operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **artifacts**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (19/19 files) ← category-specific
- `using Aspose.Pdf.Text;` (5/19 files)
- `using Aspose.Pdf.Annotations;` (1/19 files)
- `using Aspose.Pdf.Drawing;` (1/19 files)
- `using Aspose.Pdf.Facades;` (1/19 files)
- `using System;` (19/19 files)
- `using System.IO;` (19/19 files)
- `using System.Collections.Generic;` (5/19 files)
- `using System.Linq;` (1/19 files)
- `using System.Text.Json;` (1/19 files)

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
| [add-background-image-artifact](./add-background-image-artifact.cs) | Add Background Image to First PDF Page | `Document`, `Page`, `BackgroundArtifact` | Demonstrates loading a PDF, creating a BackgroundArtifact with an image stream, adding it to the ... |
| [add-bates-numbering-to-pdf-pages__v3](./add-bates-numbering-to-pdf-pages__v3.cs) | Add Bates Numbering to PDF Pages | `Document`, `AddStamp`, `TextStamp` | Shows how to load a PDF, generate sequential Bates numbers, stamp each page with the number, and ... |
| [add-bates-numbering-to-pdf](./add-bates-numbering-to-pdf.cs) | Add Bates Numbering to PDF Pages | `Document`, `TextFragment`, `Position` | The example loads a PDF, defines a batch of pagination artifacts, and inserts Bates numbers as Te... |
| [add-footer-pagination-artifact](./add-footer-pagination-artifact.cs) | Add Footer Artifact to Specific PDF Page | `Document`, `FooterArtifact`, `Page` | Shows how to load a PDF, create a FooterArtifact (pagination footer) on page 6, and save the upda... |
| [add-multiple-watermark-artifacts-to-pdf-page](./add-multiple-watermark-artifacts-to-pdf-page.cs) | Add Multiple Watermark Artifacts to a PDF Page | `Document`, `Page`, `WatermarkArtifact` | Shows how to load a PDF, create two WatermarkArtifact objects with custom text, opacity, and styl... |
| [add-rotated-watermark-artifact-to-pdf-page](./add-rotated-watermark-artifact-to-pdf-page.cs) | Add Rotated Watermark Artifact to PDF Page | `Document`, `Page`, `WatermarkArtifact` | Shows how to load a PDF, create a WatermarkArtifact with a specific rotation angle, add it to the... |
| [add-semi-transparent-text-watermark__v4](./add-semi-transparent-text-watermark__v4.cs) | Add Semi-Transparent Text Watermark to All PDF Pages | `Document`, `WatermarkArtifact`, `TextState` | Shows how to load a PDF, create a semi‑transparent text watermark with WatermarkArtifact, apply i... |
| [count-background-artifacts-per-pdf-page](./count-background-artifacts-per-pdf-page.cs) | Count Background Artifacts per PDF Page | `Document`, `Page`, `BackgroundArtifact` | Loads a PDF with Aspose.Pdf, iterates each page to count BackgroundArtifact objects, and writes a... |
| [count-pdf-pagination-artifacts](./count-pdf-pagination-artifacts.cs) | Count PDF Pagination Artifacts and Save to JSON | `Document`, `Pages`, `Count` | Loads a PDF, counts the total number of pages (pagination artifacts), and writes the count to a J... |
| [count-watermark-artifacts-per-page](./count-watermark-artifacts-per-page.cs) | Count Watermark Artifacts per PDF Page | `Document`, `Page`, `WatermarkArtifact` | Shows how to load a PDF with Aspose.Pdf, use LINQ to count WatermarkArtifact objects on each page... |
| [export-page2-artifact-rectangles-to-csv](./export-page2-artifact-rectangles-to-csv.cs) | Export Page 2 Artifacts to CSV | `Document`, `Page`, `Artifact` | Loads a PDF, extracts all artifacts from page two, and writes each artifact's rectangle coordinat... |
| [export-page7-background-artifact-images-to-csv](./export-page7-background-artifact-images-to-csv.cs) | Extract Background Image File Names from Page 7 to CSV | `Document`, `Page`, `Artifact` | Loads a PDF, accesses page 7, extracts the file names of background images from BackgroundArtifac... |
| [extract-artifact-subtypes-page9-csv](./extract-artifact-subtypes-page9-csv.cs) | Extract Artifact Subtypes from Page 9 to CSV | `Document`, `Page`, `Artifact` | Loads a PDF, accesses page 9, iterates over its artifacts, retrieves each artifact's Subtype, and... |
| [extract-background-images-from-pdf-page](./extract-background-images-from-pdf-page.cs) | Extract Background Artifact Images from PDF Page | `Document`, `Page`, `Artifact` | Loads a PDF, iterates over the artifacts on page three, extracts any background images, and saves... |
| [extract-watermark-texts-to-csv](./extract-watermark-texts-to-csv.cs) | Extract Watermark Texts from First PDF Page to CSV | `Document`, `Pages`, `Page` | Loads a PDF, reads all WatermarkArtifact texts on the first page, and writes them to a CSV file. |
| [list-watermark-artifact-rectangles-page-2](./list-watermark-artifact-rectangles-page-2.cs) | List Watermark Artifact Coordinates on PDF Page 2 | `Document`, `Page`, `Artifact` | Loads a PDF, extracts the rectangle coordinates of all WatermarkArtifact objects on the second pa... |
| [remove-bates-numbering-artifacts](./remove-bates-numbering-artifacts.cs) | Remove Bates Numbering from PDF | `Document`, `Page`, `Annotation` | Loads a PDF, finds stamp annotations used for Bates numbering on each page, removes them, and sav... |
| [replace-page-background-image](./replace-page-background-image.cs) | Replace PDF Page Background Image via BackgroundArtifact | `Document`, `Page`, `BackgroundArtifact` | Demonstrates loading a PDF, locating or creating a BackgroundArtifact on the second page, replaci... |
| [set-watermark-opacity-first-page](./set-watermark-opacity-first-page.cs) | Set Watermark Opacity on First PDF Page | `Document`, `Page`, `Artifact` | Loads a PDF, iterates over WatermarkArtifact objects on the first page, sets their opacity to 50%... |

## Category Statistics
- Total examples: 19

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for artifacts patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-17 | Run: `20261217_205836_5e4fb5`
<!-- AUTOGENERATED:END -->
