---
name: documents
description: C# examples for documents using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - documents

> **Documents** in PDF using C# / .NET -- **30** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **documents** category.
This folder contains standalone C# examples for documents operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **documents**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (30/30 files) ← category-specific
- `using Aspose.Pdf.Annotations;` (10/30 files)
- `using Aspose.Pdf.Text;` (6/30 files)
- `using Aspose.Pdf.LogicalStructure;` (5/30 files)
- `using Aspose.Pdf.Tagged;` (5/30 files)
- `using Aspose.Pdf.Operators;` (1/30 files)
- `using System;` (30/30 files)
- `using System.IO;` (22/30 files)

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
| [add-tagged-span-to-pdf](./add-tagged-span-to-pdf.cs) | Add a Tagged Span Element to a PDF | `Document`, `Save`, `ITaggedContent` | Demonstrates loading a PDF, accessing its tagged content, creating a Span element, adding it to t... |
| [configure-duplex-printing-and-zoom-open-action](./configure-duplex-printing-and-zoom-open-action.cs) | Set Duplex Printing Mode and Initial Zoom for PDF | `Document`, `PrintDuplex`, `Page` | Demonstrates how to load a PDF, configure duplex printing to flip on the long edge, set an open a... |
| [create-multi-page-pdf-with-text-fragments](./create-multi-page-pdf-with-text-fragments.cs) | Create Multi-Page PDF and Add Text to Each Page | `Document`, `Page`, `TextFragment` | Demonstrates how to create a PDF document, add multiple pages, place a TextFragment on each page,... |
| [create-pdf-add-textfragment](./create-pdf-add-textfragment.cs) | Create PDF with TextFragment | `Document`, `Page`, `TextFragment` | Shows how to create a new PDF document, add a blank page, insert a TextFragment, and save the fil... |
| [create-pdf-centered-window-ltr](./create-pdf-centered-window-ltr.cs) | Create Pdf Centered Window Ltr |  | Create Pdf Centered Window Ltr |
| [create-pdf-centered-window-title](./create-pdf-centered-window-title.cs) | Create PDF with Centered Window and Title Display | `Document`, `Pages`, `CenterWindow` | Demonstrates how to create a PDF, add a blank page, set the viewer window to open centered, enabl... |
| [create-pdf-duplex-long-edge](./create-pdf-duplex-long-edge.cs) | Create PDF with Duplex Long Edge Printing | `Document`, `PrintDuplex`, `Page` | Shows how to set the duplex printing mode to flip on the long edge, add a page with sample text, ... |
| [create-pdf-enable-displaydoctitle](./create-pdf-enable-displaydoctitle.cs) | Create Pdf Enable Displaydoctitle |  | Create Pdf Enable Displaydoctitle |
| [create-pdf-set-open-zoom-180](./create-pdf-set-open-zoom-180.cs) | Create Pdf Set Open Zoom 180 | `TextFragment`, `GoToAction`, `XYZExplicitDestination` | Create Pdf Set Open Zoom 180 |
| [create-rtl-tagged-pdf-with-span](./create-rtl-tagged-pdf-with-span.cs) | Create RTL Tagged PDF with Span Element | `Document`, `Direction`, `ITaggedContent` | Demonstrates how to generate a right‑to‑left (RTL) tagged PDF, add a span element containing Arab... |
| [create-tagged-pdf-with-span-elements](./create-tagged-pdf-with-span-elements.cs) | Create Tagged Pdf With Span Elements | `TextFragment` | Create Tagged Pdf With Span Elements |
| [create-tagged-pdf-with-zoomed-openaction](./create-tagged-pdf-with-zoomed-openaction.cs) | Create Tagged PDF with Span Element and Set Zoom OpenAction | `Document`, `Page`, `ITaggedContent` | Demonstrates how to generate a PDF, add a tagged Span element using BDC, set the document's OpenA... |
| [disable-pdf-window-title-and-centering](./disable-pdf-window-title-and-centering.cs) | Disable CenterWindow and DisplayDocTitle in PDF | `Document`, `CenterWindow`, `DisplayDocTitle` | Loads a PDF, turns off the CenterWindow and DisplayDocTitle properties, and saves the modified do... |
| [enable-display-doc-title](./enable-display-doc-title.cs) | Enable Display Doc Title |  | Enable Display Doc Title |
| [extract-zoom-factor-from-openaction](./extract-zoom-factor-from-openaction.cs) | Extract Zoom Factor From Openaction |  | Extract Zoom Factor From Openaction |
| [set-default-zoom-pdf-open-action](./set-default-zoom-pdf-open-action.cs) | Set Default Zoom Pdf Open Action | `XYZExplicitDestination` | Set Default Zoom Pdf Open Action |
| [set-duplex-printing-and-center-window](./set-duplex-printing-and-center-window.cs) | Set Duplex Printing And Center Window |  | Set Duplex Printing And Center Window |
| [set-pdf-center-window-and-duplex](./set-pdf-center-window-and-duplex.cs) | Set Pdf Center Window And Duplex |  | Set Pdf Center Window And Duplex |
| [set-pdf-centered-window](./set-pdf-centered-window.cs) | Center PDF Viewer Window | `Document`, `CenterWindow`, `Save` | Loads an existing PDF, enables the CenterWindow option so the viewer opens with a centered window... |
| [set-pdf-duplex-long-edge](./set-pdf-duplex-long-edge.cs) | Set Pdf Duplex Long Edge |  | Set Pdf Duplex Long Edge |
| [set-pdf-fullscreen-mode](./set-pdf-fullscreen-mode.cs) | Set PDF to Open in Full‑Screen Mode | `Document`, `PageMode`, `Save` | Shows how to load a PDF with Aspose.Pdf, set the document's PageMode to FullScreen, and save the ... |
| [set-pdf-open-zoom-150](./set-pdf-open-zoom-150.cs) | Set PDF OpenAction Zoom to 150% | `Document`, `Page`, `GoToAction` | The example creates a new PDF, adds a blank page, and sets the document's OpenAction to a GoToAct... |
| [set-pdf-openaction-zoom-2-5](./set-pdf-openaction-zoom-2-5.cs) | Set PDF OpenAction Zoom Factor Using GoToAction | `Document`, `GoToAction`, `XYZExplicitDestination` | Demonstrates how to load a PDF, assign an OpenAction that opens the document at a 2.5× zoom level... |
| [set-pdf-openaction-zoom-2x](./set-pdf-openaction-zoom-2x.cs) | Set PDF OpenAction Zoom to 200% with GoToAction | `Document`, `GoToAction`, `XYZExplicitDestination` | Demonstrates how to load a PDF, create a GoToAction with an XYZExplicitDestination that sets a 2.... |
| [set-pdf-openaction-zoom-75](./set-pdf-openaction-zoom-75.cs) | Set PDF Open Action Zoom to 75% | `Document`, `GoToAction`, `XYZExplicitDestination` | Demonstrates how to load a PDF, assign a GoToAction with a 75% zoom factor as the document's Open... |
| [set-pdf-reading-direction-ltr](./set-pdf-reading-direction-ltr.cs) | Set PDF Reading Direction to Left-to-Right | `Document`, `Save`, `Direction` | Demonstrates loading a PDF with Aspose.Pdf, changing its reading direction to left‑to‑right, and ... |
| [set-pdf-window-centering-rtl](./set-pdf-window-centering-rtl.cs) | Set Pdf Window Centering Rtl |  | Set Pdf Window Centering Rtl |
| [set-rtl-direction-and-display-title](./set-rtl-direction-and-display-title.cs) | Set Rtl Direction And Display Title |  | Set Rtl Direction And Display Title |
| [set-zoom-and-hide-doc-title](./set-zoom-and-hide-doc-title.cs) | Set PDF Zoom Level and Hide Document Title | `Document`, `Page`, `GoToAction` | The example loads a PDF, sets the OpenAction to display the first page at 100% zoom using a GoToA... |
| [tag-paragraph-with-span](./tag-paragraph-with-span.cs) | Tag Paragraph With Span |  | Tag Paragraph With Span |

## Category Statistics
- Total examples: 30

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for documents patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-20 | Run: `20261220_223216_c11352`
<!-- AUTOGENERATED:END -->
