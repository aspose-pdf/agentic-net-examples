---
name: layers
description: C# examples for layers using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - layers

> **Layers** in PDF using C# / .NET -- **16** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **layers** category.
This folder contains standalone C# examples for layers operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **layers**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (16/16 files) ← category-specific
- `using System;` (16/16 files)
- `using System.IO;` (16/16 files)
- `using System.Collections.Generic;` (4/16 files)
- `using System.Reflection;` (4/16 files)
- `using System.Collections;` (1/16 files)
- `using System.Linq;` (1/16 files)
- `using System.Text;` (1/16 files)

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
| [extract-first-page-layers-to-pdfs](./extract-first-page-layers-to-pdfs.cs) | Extract First Page Layers to Separate PDFs | `Document`, `Page`, `Add` | Loads a PDF, iterates through each layer on the first page, creates a new document containing onl... |
| [extract-first-page-pdf](./extract-first-page-pdf.cs) | Extract First Page of PDF and Save as Separate File | `Document`, `Page`, `Pages` | Loads a PDF document, copies its first page into a new PDF document, and saves that page as an in... |
| [extract-first-pdf-layer](./extract-first-pdf-layer.cs) | Extract First PDF Layer to Memory Stream | `Document`, `OptionalContentGroup`, `Save` | Loads a PDF, optionally enables only the first optional content group (layer), saves the result t... |
| [flatten-first-layer-pdf](./flatten-first-layer-pdf.cs) | Flatten First PDF Layer Using Aspose.Pdf | `Document`, `OptionalContentGroups`, `OptionalContentGroup` | Loads a PDF, accesses its optional content groups (layers) via reflection, flattens the first lay... |
| [flatten-first-page-layers](./flatten-first-page-layers.cs) | Flatten First Page Layers in PDF | `Document`, `Page`, `Layer` | Demonstrates loading a PDF, flattening all layers on the first page without cleaning up the conte... |
| [load-pdf-preserve-layers-ocgs](./load-pdf-preserve-layers-ocgs.cs) | Load PDF and Preserve Layers (OCGs) | `Document`, `Save` | Demonstrates loading a PDF document with Aspose.Pdf and saving it while preserving existing optio... |
| [lock-first-layer-of-first-pdf-page](./lock-first-layer-of-first-pdf-page.cs) | Lock First Layer of First PDF Page Using Aspose.Pdf | `Document`, `Page`, `Layer` | Demonstrates loading a PDF with Aspose.Pdf, accessing the first page's first layer, locking it vi... |
| [lock-layers-on-first-pdf-page](./lock-layers-on-first-pdf-page.cs) | Lock Layers on First PDF Page | `Document`, `Page`, `Layer` | Shows how to load a PDF with Aspose.Pdf, access the first page's layers, lock each layer, and sav... |
| [merge-first-page-layers-flatten-pdf](./merge-first-page-layers-flatten-pdf.cs) | Merge First Page Layers and Flatten PDF | `Document`, `Page`, `PageCollection` | Loads a PDF, merges all optional‑content groups on the first page into a single layer named "Merg... |
| [merge-first-page-layers-into-custom-ocg](./merge-first-page-layers-into-custom-ocg.cs) | Merge First Page Layers into a Custom OCG | `Document`, `Page`, `Layers` | Loads a PDF, collects all optional content groups (layers) on the first page, merges them into a ... |
| [merge-first-page-pdf-layers](./merge-first-page-pdf-layers.cs) | Merge First-Page PDF Layers into a New Layer | `Document`, `Save`, `OptionalContentGroups` | Loads a PDF, flattens the content of all first‑page optional content groups (layers) and creates ... |
| [pdf-layer-lock-status-csv-report](./pdf-layer-lock-status-csv-report.cs) | Generate CSV Report of PDF Layer Lock Status | `Document`, `OptionalContentGroups`, `Name` | Loads a PDF with Aspose.Pdf, reads each layer's Locked property (using reflection for compatibili... |
| [read-layer-locked-state-first-page](./read-layer-locked-state-first-page.cs) | Read Layer Locked State from First PDF Page | `Document`, `Page`, `Layer` | Loads a PDF, checks the Locked property of each layer on the first page, and writes the lock stat... |
| [save-pdf-as-single-layer](./save-pdf-as-single-layer.cs) | Save PDF as a Single Layer Using MemoryStream | `Document`, `Save`, `Pages` | The example loads a PDF (creating a minimal placeholder if missing), saves the entire document to... |
| [unlock-all-layers-first-page](./unlock-all-layers-first-page.cs) | Unlock All Layers on First PDF Page | `Document`, `Page`, `Layer` | Shows how to load a PDF with Aspose.Pdf, iterate over the layers on the first page, unlock any lo... |
| [unlock-first-page-layer](./unlock-first-page-layer.cs) | Unlock First Page Layer in PDF | `Document`, `Page`, `Layer` | Shows how to load a PDF with Aspose.Pdf, retrieve the first page's layers, unlock a locked layer,... |

## Category Statistics
- Total examples: 16

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for layers patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-04 | Run: `20261204_124713_8cfaa1`
<!-- AUTOGENERATED:END -->
