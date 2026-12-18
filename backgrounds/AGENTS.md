---
name: backgrounds
description: C# examples for backgrounds using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - backgrounds

> **Backgrounds** in PDF using C# / .NET -- **30** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **backgrounds** category.
This folder contains standalone C# examples for backgrounds operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **backgrounds**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (30/30 files) ← category-specific
- `using Aspose.Pdf.Drawing;` (4/30 files)
- `using Aspose.Pdf.Annotations;` (3/30 files)
- `using System;` (30/30 files)
- `using System.IO;` (30/30 files)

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
| [add-background-image-first-page-blank-page](./add-background-image-first-page-blank-page.cs) | Add Background Image to First Page and Insert Blank Page | `Document`, `Page`, `ImageStamp` | Creates a PDF, applies a background image to the first page using an ImageStamp, adds a second bl... |
| [add-background-image-to-first-pdf-page](./add-background-image-to-first-pdf-page.cs) | Add Background Image to First PDF Page | `Document`, `Page`, `ImageStamp` | Shows how to place a full‑page background image on the first page of a newly created PDF document... |
| [add-background-image-to-first-pdf-page__v2](./add-background-image-to-first-pdf-page__v2.cs) | Add Background Image to First PDF Page | `Document`, `Page`, `BackgroundArtifact` | Demonstrates loading an image into a MemoryStream, creating a BackgroundArtifact with that image,... |
| [add-background-image-to-last-page](./add-background-image-to-last-page.cs) | Add Background Image to Last Page of PDF | `Document`, `Page`, `ImageStamp` | Demonstrates how to attach a background image to the last page of a six‑page PDF using Aspose.Pdf... |
| [add-background-image-to-page-three](./add-background-image-to-page-three.cs) | Add Background Image to Page 3 of a PDF | `Document`, `Page`, `ImageStamp` | Demonstrates how to load an existing PDF, place a background image on the third page using an Ima... |
| [add-background-image-to-pdf-page](./add-background-image-to-pdf-page.cs) | Add Background Image to New PDF Page | `Document`, `Page`, `Image` | Shows how to append a blank page to an existing PDF, assign a background image (via file path or ... |
| [add-background-image-to-pdf-page__v2](./add-background-image-to-pdf-page__v2.cs) | Add Image Background to PDF Page | `Document`, `Add`, `BackgroundArtifact` | Demonstrates loading an image stream, creating a BackgroundArtifact, assigning it as the backgrou... |
| [add-background-image-to-pdf-page__v3](./add-background-image-to-pdf-page__v3.cs) | Add Background Image to PDF Page Using BackgroundArtifact | `Document`, `Page`, `BackgroundArtifact` | Shows how to create a BackgroundArtifact, set its BackgroundImage from an image stream, attach it... |
| [add-background-image-to-pdf-page__v4](./add-background-image-to-pdf-page__v4.cs) | Add Background Image to PDF Page Using Stream | `Document`, `Page`, `BackgroundArtifact` | Demonstrates creating a BackgroundArtifact, setting its BackgroundImage from a file stream, attac... |
| [add-background-image-to-pdf-page__v5](./add-background-image-to-pdf-page__v5.cs) | Add Background Image to a PDF Page | `Document`, `BackgroundArtifact`, `Page` | Demonstrates loading an image stream, creating a BackgroundArtifact with opacity, attaching it to... |
| [add-background-image-to-pdf-page__v6](./add-background-image-to-pdf-page__v6.cs) | Set Background Image on Page Five of PDF | `Document`, `Page`, `BackgroundArtifact` | Demonstrates how to create a BackgroundArtifact, assign an image stream as its background, add it... |
| [add-background-image-to-pdf-page__v7](./add-background-image-to-pdf-page__v7.cs) | Apply Background Image to PDF Page | `Document`, `Page`, `Artifacts` | Loads a PDF, creates a BackgroundArtifact with an image stream, attaches it to page 6, and saves ... |
| [add-background-image-to-pdf-page__v8](./add-background-image-to-pdf-page__v8.cs) | Add Background Image to PDF Page | `Document`, `Page`, `BackgroundArtifact` | Demonstrates opening an existing PDF with Aspose.Pdf, creating a BackgroundArtifact from an image... |
| [add-background-image-watermark-to-pdf](./add-background-image-watermark-to-pdf.cs) | Add Image Watermark as Background to PDF | `Document`, `Page`, `ImageStamp` | Shows how to load a PDF, create an ImageStamp set as a background watermark with opacity, add it ... |
| [add-decorative-background-image-to-pdf-page](./add-decorative-background-image-to-pdf-page.cs) | Add Decorative Background Image to PDF Page | `Document`, `Page`, `ImageStamp` | Demonstrates how to insert a full‑page background image into the first page of a newly created PD... |
| [add-different-background-images-to-pdf-pages](./add-different-background-images-to-pdf-pages.cs) | Add Background Images to PDF Pages | `Document`, `Page`, `ImageStamp` | Shows how to load image streams, create ImageStamp objects as background artifacts, assign each t... |
| [add-different-background-images-to-pdf-pages__v2](./add-different-background-images-to-pdf-pages__v2.cs) | Add Different Background Images to PDF Pages | `Document`, `Page`, `BackgroundArtifact` | Demonstrates how to assign a background image to individual PDF pages using BackgroundArtifact an... |
| [add-different-background-images-to-pdf-pages__v3](./add-different-background-images-to-pdf-pages__v3.cs) | Add Background Images to Specific PDF Pages | `Document`, `ImageStamp`, `PageInfo` | Shows how to load an existing PDF, apply different background images to individual pages using Im... |
| [add-image-background-to-pdf-pages](./add-image-background-to-pdf-pages.cs) | Add Background Image to PDF Pages | `Document`, `Page`, `BackgroundArtifact` | Shows how to load an image into a MemoryStream, create a BackgroundArtifact, assign it to multipl... |
| [add-same-background-image-to-multiple-pdf-pages](./add-same-background-image-to-multiple-pdf-pages.cs) | Add Same Background Image to Multiple PDF Pages | `Document`, `Page`, `BackgroundArtifact` | Demonstrates how to attach a single background image to several pages of a PDF using Aspose.Pdf's... |
| [apply-background-image-to-first-three-pdf-pages](./apply-background-image-to-first-three-pdf-pages.cs) | Add Background Image to First Three PDF Pages | `Document`, `Page`, `ImageStamp` | Demonstrates how to attach an image as a background to the first three pages of a PDF document an... |
| [create-pdf-unique-background-per-page](./create-pdf-unique-background-per-page.cs) | Add Unique Background Images to PDF Pages | `Document`, `Page`, `ImageStamp` | Shows how to create a PDF, add five pages, and set a different background image on each page usin... |
| [create-pdf-with-image-background](./create-pdf-with-image-background.cs) | Add Image Background to PDF Pages | `Document`, `Page`, `BackgroundArtifact` | Demonstrates loading an image into a MemoryStream, creating a BackgroundArtifact, applying it to ... |
| [set-different-background-colors-for-pdf-pages](./set-different-background-colors-for-pdf-pages.cs) | Create PDF with Different Page Backgrounds | `Document`, `Page`, `Color` | Demonstrates how to create a PDF, add two pages, set a distinct background color for each page, a... |
| [set-different-background-images-for-pdf-pages](./set-different-background-images-for-pdf-pages.cs) | Create PDF with Different Background Images per Page | `Document`, `Page`, `ImageStamp` | Demonstrates how to generate a PDF, add three pages, and assign a distinct background image to ea... |
| [set-page-background-image-from-stream](./set-page-background-image-from-stream.cs) | Set Page Background Image from Stream | `Document`, `Page`, `Image` | Demonstrates how to create a PDF, add a page, assign a background image using an image stream, an... |
| [set-page-background-image-from-stream__v2](./set-page-background-image-from-stream__v2.cs) | Add Background Image to PDF Page from Stream | `Document`, `Page`, `ImageStamp` | Demonstrates how to create a PDF, add a page, and set a background image using an image stream wi... |
| [set-page-background-image](./set-page-background-image.cs) | Set Page Background Image in PDF | `Document`, `Page`, `Image` | Shows how to load an image stream, assign it as the BackgroundImage of a PDF page, and save the r... |
| [set-page-background-image__v2](./set-page-background-image__v2.cs) | Set Background Image for PDF Page | `Document`, `Page`, `BackgroundArtifact` | Shows how to load an image into a memory stream, create a BackgroundArtifact, assign the image as... |
| [set-pdf-page-background-image-from-stream](./set-pdf-page-background-image-from-stream.cs) | Add Image Background to PDF Using Stream | `Document`, `ImageStamp`, `AddStamp` | Demonstrates loading an image as a stream, creating an ImageStamp marked as background, applying ... |

## Category Statistics
- Total examples: 30

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for backgrounds patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-18 | Run: `20261218_024920_d5f598`
<!-- AUTOGENERATED:END -->
