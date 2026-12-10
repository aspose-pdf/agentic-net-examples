---
name: images
description: C# examples for images using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - images

> **Images** in PDF using C# / .NET -- **144** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **images** category.
This folder contains standalone C# examples for images operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **images**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (144/144 files) ← category-specific
- `using Aspose.Pdf.Text;` (19/144 files)
- `using Aspose.Pdf.Operators;` (11/144 files)
- `using Aspose.Pdf.Drawing;` (8/144 files)
- `using Aspose.Pdf.Annotations;` (4/144 files)
- `using Aspose.Pdf.Optimization;` (2/144 files)
- `using System;` (144/144 files)
- `using System.IO;` (144/144 files)
- `using System.Collections.Generic;` (21/144 files)
- `using System.Text.Json;` (15/144 files)
- `using System.Reflection;` (6/144 files)
- `using System.Xml.Linq;` (6/144 files)
- `using System.Linq;` (5/144 files)
- `using System.Drawing;` (2/144 files)
- `using System.Text;` (2/144 files)
- `using System.Collections;` (1/144 files)
- `using System.Xml;` (1/144 files)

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
| [add-dicom-image-to-pdf-page__v2](./add-dicom-image-to-pdf-page__v2.cs) | Add DICOM Image to PDF Page with Alt Text | `Document`, `Page`, `Image` | Demonstrates inserting a DICOM image onto the fifth page of an existing PDF, setting alternative ... |
| [add-dicom-image-to-pdf-with-alt-text](./add-dicom-image-to-pdf-with-alt-text.cs) | Add DICOM Image to PDF with Alt Text and Generate Markdown | `Document`, `Page`, `Image` | This example loads an existing PDF, adds a new page, embeds a DICOM image onto that page, sets al... |
| [add-dicom-image-to-pdf](./add-dicom-image-to-pdf.cs) | Add DICOM Image to PDF with Alt Text | `Document`, `Page`, `Image` | Demonstrates loading an existing PDF, adding a new page, embedding a DICOM image using Aspose.Pdf... |
| [add-flipped-image-to-pdf-page-13](./add-flipped-image-to-pdf-page-13.cs) | Add Horizontally Flipped Image to PDF Page 13 | `Document`, `Page`, `ImageStamp` | Shows how to load a PDF, create an ImageStamp, flip it horizontally using ZoomX, place it on page... |
| [add-image-alt-text-to-pdf-export-markdown](./add-image-alt-text-to-pdf-export-markdown.cs) | Add Image with Alt Text to PDF and Export Text to Markdown | `Document`, `Page`, `XImage` | The example loads an existing PDF, adds a new page, embeds a regular image with alternative text ... |
| [add-image-fixed-width-to-pdf-page](./add-image-fixed-width-to-pdf-page.cs) | Add Image with Fixed Width to PDF Page | `Document`, `Page`, `Image` | Demonstrates loading a PDF, inserting a JPEG image onto page 2, setting its width to 180 points, ... |
| [add-image-overlay-to-pdf-page](./add-image-overlay-to-pdf-page.cs) | Add Image Overlay to PDF Page | `Document`, `Page`, `ImageStamp` | Loads a PDF, adds an image overlay to page 2 using an ImageStamp, and saves the modified document. |
| [add-image-to-first-pdf-page](./add-image-to-first-pdf-page.cs) | Add Image to First PDF Page | `Document`, `Page`, `Add` | Loads a PDF, inserts an image onto page 1 at a specified rectangle, and saves the modified document. |
| [add-image-to-page-10-pdf](./add-image-to-page-10-pdf.cs) | Add Image to Page 10 of a PDF | `Document`, `Page`, `ImageStamp` | Demonstrates loading a PDF with Aspose.Pdf, creating an ImageStamp sized to half the page, placin... |
| [add-image-to-page-nine-preserve-size](./add-image-to-page-nine-preserve-size.cs) | Add Image to Page Nine While Preserving Original Dimensions | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, ensuring it has at least nine pages, retrieving the original pixel si... |
| [add-image-to-pdf-page-low-level-operators](./add-image-to-pdf-page-low-level-operators.cs) | Add Image to PDF Page Using Low‑Level Operators | `Document`, `Page`, `XImage` | Demonstrates loading a PDF, ensuring page 15 exists, adding an image to the page's resources, and... |
| [add-image-to-pdf-page-low-level-operators__v2](./add-image-to-pdf-page-low-level-operators__v2.cs) | Add Image to PDF Page Using Low-Level Operators | `Document`, `Page`, `Add` | Loads a PDF, adds an image to page 16 using low‑level graphics operators (GSave, ConcatenateMatri... |
| [add-image-to-pdf-using-low-level-graphics-operator...](./add-image-to-pdf-using-low-level-graphics-operators.cs) | Add Image to PDF Using Low-Level Graphics Operators | `Document`, `Page`, `Add` | Demonstrates loading a PDF, inserting an image with low‑level PDF graphics operators (GSave, Conc... |
| [add-image-watermark-to-pdf-page](./add-image-watermark-to-pdf-page.cs) | Add Image Watermark to PDF Page | `Document`, `Page`, `Image` | Shows how to load a PDF, create an Image paragraph from a JPEG stream, add it to the first page, ... |
| [add-image-with-alt-text-to-page-four](./add-image-with-alt-text-to-page-four.cs) | Add Image with Alt Text to PDF Page Four | `Document`, `Page`, `XImage` | Shows how to insert a regular image onto the fourth page of an existing PDF, assign alternative t... |
| [add-image-with-alt-text-to-pdf__v2](./add-image-with-alt-text-to-pdf__v2.cs) | Add Image with Alt Text to PDF | `Document`, `Page`, `Image` | Demonstrates loading an existing PDF, adding a new page, embedding an image, setting alternative ... |
| [add-image-with-gsave-grestore](./add-image-with-gsave-grestore.cs) | Add Image with GSave and GRestore | `Document`, `Page`, `GSave` | Shows how to push the graphics state using GSave, insert an image, then restore the state with GR... |
| [add-rotated-image-to-pdf-page](./add-rotated-image-to-pdf-page.cs) | Add Rotated Image to PDF Page | `Document`, `ImageStamp`, `AddStamp` | Demonstrates loading a PDF, placing an image on page 12, rotating it 45 degrees with an ImageStam... |
| [add-scaled-image-to-page-11](./add-scaled-image-to-page-11.cs) | Add Scaled Image to Page 11 of PDF | `Document`, `PageCollection`, `Page` | Demonstrates loading a PDF with Aspose.Pdf, scaling an image to 75 % of its original height while... |
| [add-scaled-image-to-pdf-page-14](./add-scaled-image-to-pdf-page-14.cs) | Add Scaled Image to PDF Page 14 | `Document`, `ImageStamp`, `Page` | Shows how to load a PDF with Aspose.Pdf, create an ImageStamp scaled to 50% on both axes, place i... |
| [add-scaled-image-to-pdf-page-3](./add-scaled-image-to-pdf-page-3.cs) | Add Scaled Image to PDF Page 3 | `Document`, `Page`, `Rectangle` | Shows how to load a PDF with Aspose.Pdf, scale an image, place it on the third page using AddImag... |
| [add-scaled-image-to-pdf-page__v2](./add-scaled-image-to-pdf-page__v2.cs) | Add Scaled Image to PDF Page Preserving Aspect Ratio | `Document`, `Page`, `XImage` | Demonstrates loading a PDF, calculating scaled dimensions to keep an image's aspect ratio, center... |
| [add-scaled-image-to-pdf-page__v3](./add-scaled-image-to-pdf-page__v3.cs) | Add Scaled Image to PDF Page | `Document`, `Page`, `Image` | Loads a PDF, inserts a PNG image onto the first page with 50% scaling, and saves the modified doc... |
| [add-stencil-mask-to-pdf-image](./add-stencil-mask-to-pdf-image.cs) | Add Stencil Mask to PDF Image | `Document`, `Page`, `XImage` | Demonstrates loading a PDF, locating the first image on the first page, applying a stencil mask w... |
| [apply-scaling-transform-to-pdf-and-export-matrix](./apply-scaling-transform-to-pdf-and-export-matrix.cs) | Scale PDF Content with GSave/GRestore and Export Matrix to X... | `Document`, `Page`, `GSave` | Demonstrates saving the graphics state, applying a scaling matrix to a PDF page using Concatenate... |
| [apply-scaling-transform-to-pdf-pages](./apply-scaling-transform-to-pdf-pages.cs) | Apply Scaling Transform to PDF Pages and Export Matrix to CS... | `Document`, `Page`, `GSave` | The example loads a PDF, saves the graphics state, applies a scaling matrix to each page using Co... |
| [apply-stencil-mask-to-all-images](./apply-stencil-mask-to-all-images.cs) | Apply Stencil Mask to All Images in a PDF | `Document`, `Page`, `XImage` | Demonstrates loading a PDF with Aspose.Pdf, iterating through each page and image, applying a gra... |
| [apply-stencil-mask-to-pdf-images](./apply-stencil-mask-to-pdf-images.cs) | Apply Stencil Mask to All Images in a PDF | `Document`, `ImagePlacementAbsorber`, `ImagePlacement` | Loads a PDF, gathers every image placement with ImagePlacementAbsorber, applies a monochrome sten... |
| [average-image-position-to-csv](./average-image-position-to-csv.cs) | Calculate Average Image Position in PDF and Export to CSV | `Document`, `ImagePlacementAbsorber`, `Accept` | The example loads a PDF, uses ImagePlacementAbsorber to collect all image locations, computes the... |
| [calculate-pdf-image-areas](./calculate-pdf-image-areas.cs) | Calculate Image Areas in PDF Pages | `Document`, `Page`, `Resources` | Loads a PDF, iterates through each page's image resources, computes the width × height area for e... |
| ... | | | *and 114 more files* |

## Category Statistics
- Total examples: 144

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Devices.BmpDevice`
- `Aspose.Pdf.Devices.ColorDepth`
- `Aspose.Pdf.Devices.CompressionType`
- `Aspose.Pdf.Devices.EmfDevice`
- `Aspose.Pdf.Devices.PngDevice`
- `Aspose.Pdf.Devices.Resolution`
- `Aspose.Pdf.Devices.ShapeType`
- `Aspose.Pdf.Devices.TiffDevice`
- `Aspose.Pdf.Devices.TiffSettings`
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Facades.PdfExtractor`
- `Aspose.Pdf.Facades.PdfProducer`
- `Aspose.Pdf.Image`
- `Aspose.Pdf.ImportFormat`
- `Aspose.Pdf.Optimization.ImageCompressionOptions`

### Rules
- Load a PDF document: Document {doc} = new Document("{input_pdf}");
- Iterate over pages using 1‑based index: for (int {page}=1; {page} <= {doc}.Pages.Count; {page}++) { ... }
- Create a Resolution object for desired DPI: Resolution {resolution} = new Resolution({int});
- Instantiate a PngDevice with the resolution: PngDevice pngDevice = new PngDevice({resolution});
- Render a page to an output stream: pngDevice.Process({doc}.Pages[{page}], {output_stream});

### Warnings
- PdfProducer resides in the Aspose.Pdf.Facades namespace and may be deprecated in newer library versions; ensure the correct version is referenced.
- A valid Aspose.PDF license is required for production use.
- Assumes Aspose.Pdf.Devices.EmfDevice and Resolution are the correct fully qualified types; if the library version changes the namespace may differ.
- The example manually closes the MemoryStream; using a 'using' statement is recommended to ensure proper disposal.
- The code reads the entire file into a byte array before creating the MemoryStream; for large images a direct stream copy may be more efficient.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for images patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-04 | Run: `20261204_063340_cef65e`
<!-- AUTOGENERATED:END -->
