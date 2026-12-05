---
name: links
description: C# examples for links using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - links

> **Links** in PDF using C# / .NET -- **79** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **links** category.
This folder contains standalone C# examples for links operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **links**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (79/79 files) ← category-specific
- `using Aspose.Pdf.Annotations;` (78/79 files) ← category-specific
- `using Aspose.Pdf.Text;` (7/79 files)
- `using System;` (79/79 files)
- `using System.IO;` (79/79 files)
- `using System.Collections.Generic;` (25/79 files)
- `using System.Text.Json;` (10/79 files)
- `using System.Linq;` (6/79 files)
- `using System.Text;` (4/79 files)
- `using System.Xml.Linq;` (3/79 files)
- `using System.Drawing;` (2/79 files)
- `using System.Reflection;` (1/79 files)
- `using System.Xml;` (1/79 files)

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
| [add-external-hyperlink-to-pdf](./add-external-hyperlink-to-pdf.cs) | Add External Hyperlink to PDF with LinkAnnotation | `Document`, `Page`, `Rectangle` | Shows how to load a PDF, create a LinkAnnotation that points to an external URL using GoToURIActi... |
| [add-external-hyperlinks-to-pdf-pages](./add-external-hyperlinks-to-pdf-pages.cs) | Add External Hyperlinks to PDF Pages | `Document`, `Page`, `Rectangle` | Shows how to load a PDF, create LinkAnnotation objects with GoToURIAction on different pages, and... |
| [add-free-text-and-link-annotations](./add-free-text-and-link-annotations.cs) | Add Free‑Text and Link Annotations with Hyperlink to PDF | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, placing a free‑text annotation and a clickable link annotation on the... |
| [add-goto-link-annotation-xyz-destination__v2](./add-goto-link-annotation-xyz-destination__v2.cs) | Add GoTo Link Annotation with XYZ Destination | `Document`, `Page`, `Rectangle` | Demonstrates how to add a link annotation to a PDF page that uses a GoToAction with an XYZ explic... |
| [add-https-link-annotation-to-pdf__v2](./add-https-link-annotation-to-pdf__v2.cs) | Add HTTPS Link Annotation to PDF | `Document`, `Page`, `Rectangle` | Shows how to create a clickable link annotation that opens a secure HTTPS URL, customize its bord... |
| [add-hyperlink-annotation-no-border](./add-hyperlink-annotation-no-border.cs) | Add Hyperlink Annotation with No Border to PDF | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a link annotation that points to an external URL, setting it... |
| [add-hyperlink-annotation-no-border__v2](./add-hyperlink-annotation-no-border__v2.cs) | Add Hyperlink Annotation without Border to PDF | `Document`, `Page`, `Rectangle` | Demonstrates loading a PDF, creating a LinkAnnotation with a GoToURIAction, setting its border wi... |
| [add-hyperlink-to-pdf-page-hide-border](./add-hyperlink-to-pdf-page-hide-border.cs) | Add Hyperlink to PDF Page and Hide Its Border | `Document`, `Page`, `Rectangle` | Loads a PDF, creates a link annotation on page 7 that navigates to the same page, hides the annot... |
| [add-link-and-freetext-annotations-hide-borders](./add-link-and-freetext-annotations-hide-borders.cs) | Add Link and Free Text Annotations with Hidden Borders to PD... | `Document`, `Page`, `LinkAnnotation` | Demonstrates loading a PDF, adding a LinkAnnotation with a GoToURIAction and a FreeTextAnnotation... |
| [add-link-annotation-goto-page-10](./add-link-annotation-goto-page-10.cs) | Add GoTo Link Annotation to PDF Page | `Document`, `Page`, `LinkAnnotation` | Demonstrates how to create a LinkAnnotation that navigates to page 10 using a GoToAction with an ... |
| [add-link-annotation-goto-uri-to-pdf-page](./add-link-annotation-goto-uri-to-pdf-page.cs) | Add Link Annotation with GoToURIAction to PDF Page | `Document`, `Page`, `Rectangle` | Demonstrates how to place a clickable link annotation on a specific PDF page that opens a web URL... |
| [add-link-annotation-remote-action](./add-link-annotation-remote-action.cs) | Add Link Annotation with Border and Remote GoTo Action | `Document`, `Page`, `LinkAnnotation` | Demonstrates how to place a link annotation with a colored border on a PDF page and assign a GoTo... |
| [add-local-hyperlink-to-page-20](./add-local-hyperlink-to-page-20.cs) | Add Local Hyperlink to Page 20 in PDF | `Document`, `Page`, `TextFragment` | Demonstrates loading a PDF, creating a TextFragment as visible link text, adding a LinkAnnotation... |
| [add-local-hyperlink-to-pdf](./add-local-hyperlink-to-pdf.cs) | Add Local Hyperlink to PDF Using TextFragment and LinkAnnota... | `Document`, `Page`, `TextFragment` | Demonstrates loading a PDF, creating a visible TextFragment hyperlink, attaching a LinkAnnotation... |
| [add-multiple-link-annotations-go-to-uri](./add-multiple-link-annotations-go-to-uri.cs) | Add Multiple Link Annotations with GoToURIAction to PDF Page... | `Document`, `Page`, `Rectangle` | The example opens an existing PDF, adds a LinkAnnotation with a GoToURIAction on two different pa... |
| [add-multiple-link-annotations-with-different-borde...](./add-multiple-link-annotations-with-different-borders.cs) | Add Multiple Link Annotations with Different Borders to a PD... | `Document`, `Page`, `LinkAnnotation` | Demonstrates how to add several LinkAnnotation objects with distinct border styles and colors to ... |
| [add-remote-link-annotation-to-pdf__v2](./add-remote-link-annotation-to-pdf__v2.cs) | Add Remote Link Annotation to PDF | `Document`, `Rectangle`, `LinkAnnotation` | Shows how to create a LinkAnnotation with a GoToRemoteAction that points to a PDF file in a subfo... |
| [add-remote-link-annotation-to-pdf__v3](./add-remote-link-annotation-to-pdf__v3.cs) | Add Remote Link Annotation to PDF Page | `Document`, `Page`, `Rectangle` | Demonstrates how to place a LinkAnnotation on page three that opens an external PDF using a GoToR... |
| [change-link-annotation-border-color](./change-link-annotation-border-color.cs) | Change Link Annotation Border Color in PDF | `Document`, `Page`, `Annotation` | Shows how to locate a LinkAnnotation on the first page of a PDF, modify its border color, and sav... |
| [count-link-annotations-page](./count-link-annotations-page.cs) | Count Link Annotations on a Specific PDF Page | `Document`, `Page`, `Annotation` | Shows how to load a PDF with Aspose.Pdf, select page 2, count the LinkAnnotation objects on that ... |
| [count-link-annotations](./count-link-annotations.cs) | Count Link Annotations in a PDF | `Document`, `Page`, `Annotation` | Loads a PDF, iterates through all pages, counts the LinkAnnotation objects, and writes the total ... |
| [count-link-annotations__v2](./count-link-annotations__v2.cs) | Count Link Annotations in a PDF | `Document`, `Page`, `Annotation` | Loads a PDF, iterates through its pages, counts all LinkAnnotation objects, and writes the total ... |
| [create-internal-hyperlink-to-page-five](./create-internal-hyperlink-to-page-five.cs) | Create Internal PDF Hyperlink to Page Five | `Document`, `TextFragment`, `LocalHyperlink` | Loads a PDF, adds an invisible target paragraph on page 5 and a visible link on page 1 using Loca... |
| [create-link-annotation-goto-action](./create-link-annotation-goto-action.cs) | Create Link Annotation with GoTo Action to a Specific Page P... | `Document`, `Page`, `LinkAnnotation` | Demonstrates how to add a clickable link annotation that jumps to page two at coordinates (50,750... |
| [create-link-annotation-goto-remote](./create-link-annotation-goto-remote.cs) | Create Link Annotation with GoToRemoteAction to Open a Local... | `Document`, `Page`, `Rectangle` | Demonstrates how to add a clickable link annotation to a PDF page that opens another local PDF fi... |
| [create-link-annotation-remote-pdf](./create-link-annotation-remote-pdf.cs) | Create Link Annotation with Remote PDF Action | `Document`, `Page`, `Rectangle` | Demonstrates how to add a link annotation on page 3 of a PDF that opens an external PDF using a G... |
| [extract-duplicate-link-uris](./extract-duplicate-link-uris.cs) | Extract and Report Duplicate Link URIs from PDF | `Document`, `Page`, `Annotation` | Loads a PDF, scans all pages for link annotations, counts each URI case‑insensitively, and writes... |
| [extract-external-links-from-pdf-page](./extract-external-links-from-pdf-page.cs) | Extract External Links from a Specific PDF Page | `Document`, `Page`, `Annotation` | Loads a PDF, selects page 24, extracts all external URI links from link annotations, and outputs ... |
| [extract-hyperlink-annotations-page-3](./extract-hyperlink-annotations-page-3.cs) | Extract Hyperlink Annotations from PDF Page 3 | `Document`, `Page`, `LinkAnnotation` | Loads a PDF, checks for a third page, extracts all hyperlink (LinkAnnotation) rectangles and thei... |
| [extract-hyperlink-annotations-page1](./extract-hyperlink-annotations-page1.cs) | Extract Hyperlink Annotations from First PDF Page | `Document`, `Page`, `Annotation` | Loads a PDF, selects all LinkAnnotation objects on page 1, and writes their rectangle coordinates... |
| ... | | | *and 49 more files* |

## Category Statistics
- Total examples: 79

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Annotations.Annotation`
- `Aspose.Pdf.Annotations.Border`
- `Aspose.Pdf.Annotations.DefaultAppearance`
- `Aspose.Pdf.Annotations.FreeTextAnnotation`
- `Aspose.Pdf.Annotations.GoToAction`
- `Aspose.Pdf.Annotations.GoToRemoteAction`
- `Aspose.Pdf.Annotations.GoToURIAction`
- `Aspose.Pdf.Annotations.LinkAnnotation`
- `Aspose.Pdf.Annotations.XYZExplicitDestination`
- `Aspose.Pdf.Color`
- `Aspose.Pdf.Document`
- `Aspose.Pdf.FileSpecification`
- `Aspose.Pdf.GoToRemoteAction`
- `Aspose.Pdf.LaunchAction`
- `Aspose.Pdf.LocalHyperlink`

### Rules
- Set {doc}.OpenAction = null to remove any action that executes when the PDF is opened.
- Persist the changes by calling {doc}.Save({output_pdf}).
- Create a LinkAnnotation on {page} using a {rect}, optionally set its Border.Width to {int}, assign its Action to a new GoToURIAction({string_literal}) and add it to {page}.Annotations.
- Create a FreeTextAnnotation on {page} using a {rect}, set its Contents to {string_literal}, define its DefaultAppearance with a {font} of size {int} and {color}, assign a Border (can reuse the same Border object) and add it to {page}.Annotations.
- After modifying annotations, save the {doc} to {output_pdf}.

### Warnings
- The exact type of the OpenAction property is not captured; it is assumed to be assignable from null.
- The same Border instance is reused for multiple annotations; modifying it later will affect all annotations that share it.
- GoToURIAction expects a fully qualified URL (including scheme, e.g., "https://www.aspose.com"); providing only a domain may lead to navigation issues.
- The exact namespace for GoToRemoteAction is assumed to be Aspose.Pdf; it may reside in a sub‑namespace such as Aspose.Pdf.Actions.
- The example assumes the LinkAnnotation's Action is always a GoToURIAction; other action types (e.g., GoToRemoteAction) would require additional handling.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for links patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-04 | Run: `20261204_184055_e27b06`
<!-- AUTOGENERATED:END -->
