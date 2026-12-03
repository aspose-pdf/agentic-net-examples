---
name: fonts
description: C# examples for fonts using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - fonts

> **Fonts** in PDF using C# / .NET -- **25** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **fonts** category.
This folder contains standalone C# examples for fonts operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **fonts**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (25/25 files) ← category-specific
- `using Aspose.Pdf.Text;` (22/25 files) ← category-specific
- `using Aspose.Pdf.LogicalStructure;` (2/25 files)
- `using Aspose.Pdf.Tagged;` (2/25 files)
- `using System;` (25/25 files)
- `using System.IO;` (18/25 files)
- `using System.Collections.Generic;` (2/25 files)
- `using Microsoft.CSharp.RuntimeBinder;` (1/25 files)
- `using System.Reflection;` (1/25 files)
- `using System.Text.Json;` (1/25 files)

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
| [add-verdana-text-to-pdf](./add-verdana-text-to-pdf.cs) | Add Verdana Text to PDF | `Document`, `Page`, `TextFragment` | Shows how to create a PDF, add a page, insert a TextFragment, set its font to Verdana, and save t... |
| [create-pdf-embedded-font-hide-menubar](./create-pdf-embedded-font-hide-menubar.cs) | Create PDF with Embedded Font and Hide Menubar | `Document`, `Page`, `FindFont` | Demonstrates how to create a PDF, embed a system font, add text, set the viewer preference to hid... |
| [create-pdf-embedded-subsetted-tahoma-font](./create-pdf-embedded-subsetted-tahoma-font.cs) | Create PDF with Embedded Subsetted Tahoma Font | `Document`, `Page`, `FindFont` | Demonstrates how to generate a PDF, add a page, embed the Tahoma font, enable subsetting, and sav... |
| [create-pdf-hidden-toolbar-embedded-font](./create-pdf-hidden-toolbar-embedded-font.cs) | Create PDF with Hidden Toolbar and Embedded Font | `Document`, `Page`, `FontRepository` | Demonstrates how to generate a PDF, hide the viewer toolbar, embed a TrueType font, add a text fr... |
| [create-pdf-ltr-calibri](./create-pdf-ltr-calibri.cs) | Create PDF with LTR Direction and Calibri Font | `Document`, `Page`, `TextFragment` | Demonstrates how to create a PDF, set its reading direction to left‑to‑right, apply the Calibri f... |
| [create-pdf-mixed-embedded-fonts](./create-pdf-mixed-embedded-fonts.cs) | Create PDF with Mixed Embedded Fonts | `Document`, `Page`, `FindFont` | Demonstrates how to create a PDF, add a page, insert TextFragments using different fonts (Arial, ... |
| [create-pdf-subset-helvetica-font](./create-pdf-subset-helvetica-font.cs) | Create PDF with Subset Helvetica Font | `Document`, `Page`, `FontRepository` | Demonstrates how to embed a subset of the Helvetica font (via an Arial TTF substitution) into a P... |
| [create-pdf-varied-text-embedded-font](./create-pdf-varied-text-embedded-font.cs) | Create PDF with Varied Text Sizes and Embedded Font | `Document`, `Page`, `FontRepository` | The example creates a PDF document, adds a page, embeds the Arial font, and inserts three TextFra... |
| [create-pdf-with-embedded-courier-font](./create-pdf-with-embedded-courier-font.cs) | Create PDF with Embedded Courier Font | `Document`, `Page`, `TextFragment` | Shows how to generate a PDF, add a page, insert a TextFragment using the Courier font, embed the ... |
| [create-pdf-with-embedded-georgia-font](./create-pdf-with-embedded-georgia-font.cs) | Create PDF with Embedded Georgia Font | `Document`, `Page`, `TextFragment` | Shows how to create a PDF, add a page, embed the Georgia font, and save the document as GeorgiaEm... |
| [create-pdf-with-embedded-subset-font](./create-pdf-with-embedded-subset-font.cs) | Create PDF with Embedded Subset Font | `Document`, `Page`, `FontRepository` | Demonstrates how to create a PDF, add a page, load an external TrueType font, apply it to a text ... |
| [create-pdf-with-embedded-system-font](./create-pdf-with-embedded-system-font.cs) | Create PDF with Embedded System Font | `Document`, `Page`, `FontRepository` | Shows how to embed a system font such as Arial into a PDF using Aspose.Pdf and save the resulting... |
| [create-pdf-with-symbol-font](./create-pdf-with-symbol-font.cs) | Create PDF with Symbol Font Text | `Document`, `Page`, `TextFragment` | Shows how to create a PDF document, add a page, set the built‑in Symbol font for a TextFragment, ... |
| [create-rtl-pdf-with-embedded-font](./create-rtl-pdf-with-embedded-font.cs) | Create RTL PDF with Embedded Font | `Document`, `Direction`, `Page` | Demonstrates how to generate a PDF with right‑to‑left reading direction, embed a TrueType font vi... |
| [create-rtl-pdf-with-impact-font](./create-rtl-pdf-with-impact-font.cs) | Create RTL PDF with Impact Font | `Document`, `Direction`, `Page` | Demonstrates how to create a PDF, set right‑to‑left reading direction, apply the Impact font to a... |
| [create-tagged-pdf-with-embedded-font](./create-tagged-pdf-with-embedded-font.cs) | Create Tagged PDF with Embedded Font | `Document`, `ITaggedContent`, `StructureElement` | Demonstrates how to generate a PDF, add a tagged Span element, embed a font, and save the documen... |
| [create-tagged-pdf-with-span-and-font-list](./create-tagged-pdf-with-span-and-font-list.cs) | Create Tagged PDF with Span and Export Font List | `Document`, `ITaggedContent`, `SpanElement` | Demonstrates how to generate a PDF, add a tagged Span element using BDC, and extract all fonts us... |
| [extract-font-names-from-pdf](./extract-font-names-from-pdf.cs) | Extract Font Names from PDF | `Document`, `FontUtilities`, `GetAllFonts` | Loads a PDF file, retrieves all fonts used in the document via FontUtilities.GetAllFonts, and wri... |
| [extract-font-names-from-pdf__v2](./extract-font-names-from-pdf__v2.cs) | Extract Font Names from PDF | `Document`, `Load`, `FontUtilities` | Loads a PDF document, retrieves all fonts used via FontUtilities, and writes each font name to a ... |
| [extract-font-names-from-pdf__v3](./extract-font-names-from-pdf__v3.cs) | Extract Font Names from PDF and Export to JSON | `Document`, `FontUtilities`, `Font` | Loads a PDF, retrieves all fonts used in the document, writes the font names to a JSON file, and ... |
| [extract-font-names-to-csv](./extract-font-names-to-csv.cs) | Extract Font Names from PDF to CSV | `Document`, `FontUtilities`, `Font` | Loads a PDF document, retrieves all fonts used via FontUtilities, and writes each font name to a ... |
| [load-pdf-set-duplex-export-font-list](./load-pdf-set-duplex-export-font-list.cs) | Load PDF, Set Duplex Mode, and Export Font List | `Document`, `Save`, `FontUtilities` | The example loads a PDF, optionally sets duplex printing to flip long edge, saves the modified do... |
| [log-font-substitutions-while-saving-pdf](./log-font-substitutions-while-saving-pdf.cs) | Log Font Substitutions While Saving PDF | `Document`, `Save`, `FontSubstitution` | Demonstrates how to attach the FontSubstitution event to a PDF document, capture original and sub... |
| [log-font-substitutions-while-saving-pdf__v2](./log-font-substitutions-while-saving-pdf__v2.cs) | Log Font Substitutions While Saving PDF | `Document`, `FontSubstitution`, `TextAbsorber` | Shows how to attach a FontSubstitution event to a PDF document, record each substitution to a tex... |
| [subset-all-fonts-pdf](./subset-all-fonts-pdf.cs) | Subset All Fonts in a PDF Document | `Document`, `Page`, `TextFragment` | Creates a PDF, adds a text fragment, then uses FontUtilities.SubsetFonts with SubsetAllFonts to e... |

## Category Statistics
- Total examples: 25

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for fonts patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-02 | Run: `20261202_214113_01b6e6`
<!-- AUTOGENERATED:END -->
