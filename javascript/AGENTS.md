---
name: javascript
description: C# examples for javascript using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - javascript

> **Javascript** in PDF using C# / .NET -- **44** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **javascript** category.
This folder contains standalone C# examples for javascript operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **javascript**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (44/44 files) ← category-specific
- `using Aspose.Pdf.Annotations;` (32/44 files) ← category-specific
- `using Aspose.Pdf.Forms;` (1/44 files)
- `using System;` (44/44 files)
- `using System.IO;` (43/44 files)
- `using System.Linq;` (4/44 files)
- `using System.Collections;` (1/44 files)
- `using System.Collections.Generic;` (1/44 files)
- `using System.Reflection;` (1/44 files)
- `using System.Text.Json;` (1/44 files)
- `using System.Text.RegularExpressions;` (1/44 files)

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
| [add-custom-menu-item-to-pdf](./add-custom-menu-item-to-pdf.cs) | Add Custom Menu Item to PDF via JavaScript | `Document`, `JavascriptAction`, `OpenAction` | Demonstrates loading a PDF with Aspose.Pdf, injecting a JavaScript OpenAction that registers a cu... |
| [add-document-level-javascript-to-pdf](./add-document-level-javascript-to-pdf.cs) | Add Document-Level JavaScript to PDF | `Document`, `Document(string)`, `JavascriptAction` | Loads an existing PDF, defines a custom JavaScript function, assigns it as the document's OpenAct... |
| [add-document-level-javascript-to-pdf__v2](./add-document-level-javascript-to-pdf__v2.cs) | Add Document-Level JavaScript to PDF | `Document`, `JavascriptAction`, `OpenAction` | Shows how to load a PDF with Aspose.Pdf, attach a document‑level JavaScript action that defines a... |
| [add-document-level-javascript-to-pdf__v3](./add-document-level-javascript-to-pdf__v3.cs) | Add Document-Level JavaScript to PDF | `Document`, `ctor(string)`, `JavascriptAction` | Loads an existing PDF, attaches a JavaScript action that writes a message to the PDF console, and... |
| [add-document-level-javascript-to-pdf__v4](./add-document-level-javascript-to-pdf__v4.cs) | Add Document-Level JavaScript to PDF | `Document`, `Load`, `JavascriptAction` | Demonstrates loading a PDF with Aspose.Pdf, attaching a document‑level JavaScript action that cal... |
| [add-document-level-javascript-to-pdf__v5](./add-document-level-javascript-to-pdf__v5.cs) | Add Document-Level JavaScript to PDF | `Document`, `JavascriptAction`, `OpenAction` | Loads an existing PDF, embeds a reusable JavaScript utility function at the document level using ... |
| [add-document-level-javascript-to-pdf__v6](./add-document-level-javascript-to-pdf__v6.cs) | Add Document-Level JavaScript to PDF | `Document`, `JavascriptAction`, `JavaScript` | Shows how to load a PDF, add a named document‑level JavaScript entry, set an OpenAction to run th... |
| [add-document-level-javascripts-to-pdf](./add-document-level-javascripts-to-pdf.cs) | Add Document-Level JavaScripts to PDF | `Document`, `ctor`, `JavaScript` | Demonstrates loading a PDF with Aspose.Pdf, adding two document‑level JavaScript actions identifi... |
| [add-expiry-javascript-to-pdf](./add-expiry-javascript-to-pdf.cs) | Add Expiry JavaScript to PDF | `Document`, `JavascriptAction`, `OpenAction` | Demonstrates loading a PDF with Aspose.Pdf, embedding a JavaScript action that automatically clos... |
| [add-expiry-javascript-to-pdf__v2](./add-expiry-javascript-to-pdf__v2.cs) | Add Expiry JavaScript to PDF to Auto-Close After Date | `Document`, `OpenAction`, `Save` | Demonstrates loading a PDF with Aspose.Pdf, attaching a JavaScript OpenAction that closes the doc... |
| [add-expiry-script-to-pdf](./add-expiry-script-to-pdf.cs) | Add Expiry JavaScript to PDF | `Document`, `JavascriptAction`, `OpenAction` | Demonstrates loading a PDF with Aspose.Pdf, embedding a JavaScript action that closes the documen... |
| [add-hidden-form-field-with-javascript](./add-hidden-form-field-with-javascript.cs) | Add Hidden Form Field and Open‑Document JavaScript to PDF | `Document`, `TextBoxField`, `Rectangle` | Demonstrates loading a PDF, creating a hidden text box form field, attaching a document‑level Jav... |
| [add-javascript-and-link-annotation-to-pdf](./add-javascript-and-link-annotation-to-pdf.cs) | Add JavaScript Actions and Link Annotation to PDF | `Document`, `JavascriptAction`, `Page` | The example loads an existing PDF, sets a document‑level JavaScript action that runs when the fil... |
| [add-javascript-link-toggle-field-visibility](./add-javascript-link-toggle-field-visibility.cs) | Create JavaScript Link Annotation to Toggle PDF Form Field V... | `Document`, `Page`, `Rectangle` | Loads a PDF, adds a link annotation on the first page, and assigns a JavaScript action that toggl... |
| [add-javascript-open-action-modify-metadata](./add-javascript-open-action-modify-metadata.cs) | Add JavaScript Open Action to Modify PDF Metadata | `Document`, `JavascriptAction`, `OpenAction` | Demonstrates loading a PDF with Aspose.Pdf, assigning a JavaScript action that updates the docume... |
| [add-javascript-open-action-to-pdf__v3](./add-javascript-open-action-to-pdf__v3.cs) | Add JavaScript Open Action to PDF | `Document`, `JavascriptAction`, `OpenAction` | Shows how to load a PDF with Aspose.Pdf, assign a JavaScript action that runs when the document o... |
| [add-javascript-open-action-to-pdf__v4](./add-javascript-open-action-to-pdf__v4.cs) | Add JavaScript Open Action to PDF | `Document`, `JavascriptAction`, `OpenAction` | Shows how to load a PDF with Aspose.Pdf, assign a JavaScript action that changes the viewer's bac... |
| [add-javascript-open-action-to-pdf__v5](./add-javascript-open-action-to-pdf__v5.cs) | Add JavaScript Open Action to PDF | `Document`, `JavascriptAction`, `OpenAction` | Demonstrates how to load a PDF with Aspose.Pdf, assign a JavaScript action that sets viewer prefe... |
| [add-javascript-openaction-to-pdf](./add-javascript-openaction-to-pdf.cs) | Add JavaScript OpenAction to PDF | `Document`, `Add`, `JavascriptAction` | Creates a new PDF, adds a blank page, assigns a JavaScript alert as the document's OpenAction, an... |
| [add-javascript-openaction-to-pdf__v2](./add-javascript-openaction-to-pdf__v2.cs) | Add JavaScript OpenAction to PDF | `Document`, `JavascriptAction`, `OpenAction` | Demonstrates loading a PDF with Aspose.Pdf, assigning a JavaScript action that runs when the docu... |
| [add-javascript-zoom-link-to-pdf-page](./add-javascript-zoom-link-to-pdf-page.cs) | Add JavaScript Zoom Link to PDF Page | `Document`, `Page`, `Rectangle` | Loads a PDF, adds a link annotation on the third page that runs JavaScript to set the view zoom, ... |
| [add-open-action-javascript-to-pdf](./add-open-action-javascript-to-pdf.cs) | Add Open Action JavaScript to PDF | `Document`, `OpenAction`, `Save` | Demonstrates loading a PDF with Aspose.Pdf, adding a document‑level JavaScript action that alerts... |
| [add-openaction-javascript-set-pdf-title](./add-openaction-javascript-set-pdf-title.cs) | Add OpenAction JavaScript to Set PDF Title | `Document`, `JavascriptAction`, `OpenAction` | Shows how to load a PDF with Aspose.Pdf, attach a JavaScript action that changes the document tit... |
| [add-openaction-javascript-to-pdf](./add-openaction-javascript-to-pdf.cs) | Add OpenAction JavaScript to PDF with Aspose.Pdf | `Document`, `JavaScript`, `OpenAction` | The example loads a PDF, enumerates any existing JavaScript entries, adds a new script as the doc... |
| [add-print-dialog-javascript-to-pdf](./add-print-dialog-javascript-to-pdf.cs) | Add Print Dialog JavaScript to PDF | `Document`, `JavascriptAction`, `OpenAction` | Demonstrates loading a PDF with Aspose.Pdf, assigning a document‑level JavaScript action that ope... |
| [combine-pdf-javascript-scripts](./combine-pdf-javascript-scripts.cs) | Combine PDF JavaScript Scripts | `Document`, `JavaScriptCollection`, `this[]` | The example loads a PDF with Aspose.Pdf, reads JavaScript actions named "ScriptA" and "ScriptB", ... |
| [disable-pdf-printing-openaction](./disable-pdf-printing-openaction.cs) | Disable PDF Printing via OpenAction JavaScript | `Document`, `JavascriptAction`, `OpenAction` | Loads a PDF, embeds JavaScript that overrides the print function to disable printing, assigns it ... |
| [duplicate-pdf-javascript-action](./duplicate-pdf-javascript-action.cs) | Duplicate PDF Document JavaScript OpenAction | `Document`, `JavascriptAction`, `OpenAction` | Loads a PDF, extracts the document‑level JavaScript OpenAction, creates a copy of the script, att... |
| [embed-expiry-javascript-in-pdf](./embed-expiry-javascript-in-pdf.cs) | Embed Expiry JavaScript in PDF | `Document`, `OpenAction`, `Save` | Demonstrates loading a PDF with Aspose.Pdf, adding a JavaScript action that closes the document a... |
| [export-pdf-javascript-keys-to-json](./export-pdf-javascript-keys-to-json.cs) | Export PDF JavaScript Keys to JSON | `Document`, `JavaScript`, `JavaScriptCollection` | Loads a PDF, extracts all JavaScript entry names from the document, and writes them to a formatte... |
| ... | | | *and 14 more files* |

## Category Statistics
- Total examples: 44

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for javascript patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-04 | Run: `20261204_083741_8b263c`
<!-- AUTOGENERATED:END -->
