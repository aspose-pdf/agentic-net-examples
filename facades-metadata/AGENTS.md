---
name: facades-metadata
description: C# examples for facades-metadata using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-metadata

> **Facades metadata** in PDF using C# / .NET -- **163** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-metadata** category.
This folder contains standalone C# examples for facades-metadata operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-metadata**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (157/163 files) ← category-specific
- `using Aspose.Pdf;` (69/163 files)
- `using Aspose.Pdf.LogicalStructure;` (1/163 files)
- `using Aspose.Pdf.Tagged;` (1/163 files)
- `using Aspose.Pdf.Text;` (1/163 files)
- `using System;` (163/163 files)
- `using System.IO;` (163/163 files)
- `using System.Text;` (17/163 files)
- `using System.Collections.Generic;` (11/163 files)
- `using System.Linq;` (9/163 files)
- `using System.Xml.Linq;` (8/163 files)
- `using System.Text.Json;` (7/163 files)
- `using System.Collections;` (2/163 files)
- `using System.Threading.Tasks;` (2/163 files)
- `using System.Xml;` (2/163 files)
- `using System.Text.Json.Serialization;` (1/163 files)
- `using System.Text.RegularExpressions;` (1/163 files)

## Common Code Pattern

Most files in this category use `PdfFileInfo` from `Aspose.Pdf.Facades`:

```csharp
PdfFileInfo tool = new PdfFileInfo();
tool.BindPdf("input.pdf");
// ... PdfFileInfo operations ...
tool.Save("output.pdf");
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [add-and-retrieve-custom-pdf-metadata](./add-and-retrieve-custom-pdf-metadata.cs) | Add and Retrieve Custom PDF Metadata using PdfFileInfo | `PdfFileInfo`, `SetMetaInfo`, `GetMetaInfo` | Demonstrates how to load a PDF with the PdfFileInfo facade, add a custom metadata entry, retrieve... |
| [add-custom-metadata-field-to-pdf](./add-custom-metadata-field-to-pdf.cs) | Update PDF Metadata with a Version Field | `PdfFileInfo`, `SetMetaInfo`, `Save` | Loads an existing PDF, adds or updates a custom metadata entry named "Version" while preserving a... |
| [add-custom-metadata-reviewedby-to-pdf](./add-custom-metadata-reviewedby-to-pdf.cs) | Add Custom 'ReviewedBy' Metadata to PDF | `PdfFileInfo`, `SetMetaInfo`, `Save` | Shows how to add a custom metadata field named "ReviewedBy" to a PDF using Aspose.Pdf.Facades Pdf... |
| [add-custom-metadata-to-pdf-export-header-json](./add-custom-metadata-to-pdf-export-header-json.cs) | Export PDF Custom Metadata to JSON | `PdfFileInfo`, `BindPdf`, `SetMetaInfo` | Loads a PDF with PdfFileInfo, adds a custom metadata entry, and writes the PDF header metadata to... |
| [add-custom-metadata-to-pdf-export-json](./add-custom-metadata-to-pdf-export-json.cs) | Add Custom Metadata to PDF Header and Export as JSON | `PdfFileInfo`, `Header` | Demonstrates loading a PDF with Aspose.Pdf.Facades.PdfFileInfo, adding custom metadata entries to... |
| [add-custom-metadata-to-pdf](./add-custom-metadata-to-pdf.cs) | Add Custom Metadata to PDF using PdfFileInfo | `PdfFileInfo`, `SetMetaInfo`, `Save` | Demonstrates how to add a custom metadata entry to a PDF file with Aspose.Pdf.Facades PdfFileInfo... |
| [add-custom-metadata-to-pdf__v2](./add-custom-metadata-to-pdf__v2.cs) | Add Custom Metadata to PDF using PdfFileInfo | `PdfFileInfo`, `ctor`, `SetMetaInfo` | Demonstrates how to load a PDF with PdfFileInfo, add a custom metadata entry, and save the update... |
| [add-custom-metadata-to-pdf__v3](./add-custom-metadata-to-pdf__v3.cs) | Add Custom Metadata to PDF using PdfFileInfo | `PdfFileInfo`, `SetMetaInfo`, `Save` | Demonstrates how to load a PDF, add custom metadata entries with PdfFileInfo, and save the update... |
| [add-custom-metadata-to-pdf__v4](./add-custom-metadata-to-pdf__v4.cs) | Set and Retrieve Custom PDF Metadata | `PdfFileInfo`, `SetMetaInfo`, `GetMetaInfo` | Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, add a custom metadata entry, ... |
| [add-custom-metadata-to-pdf__v5](./add-custom-metadata-to-pdf__v5.cs) | Add Custom Metadata to PDF and Verify | `PdfFileInfo`, `SetMetaInfo`, `GetMetaInfo` | Demonstrates loading a PDF with PdfFileInfo, adding a custom metadata entry, retrieving it for ve... |
| [add-custom-metadata-to-pdf__v6](./add-custom-metadata-to-pdf__v6.cs) | Add Custom Metadata to PDF and Export to Text | `PdfFileInfo`, `SetMetaInfo`, `GetMetaInfo` | Loads a PDF with PdfFileInfo, sets a custom metadata entry "Department" to "R&D", saves the PDF, ... |
| [add-custom-metadata-to-pdf__v7](./add-custom-metadata-to-pdf__v7.cs) | Add Custom XMP Metadata to PDF and Export to Text | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind a PDF to the XMP metadata facade, add a custom metadata entry (ProjectPh... |
| [add-custom-metadata-to-pdf__v8](./add-custom-metadata-to-pdf__v8.cs) | Add Custom Metadata to PDF and Export Custom Entries | `PdfFileInfo`, `SetMetaInfo`, `Save` | Shows how to add or update a custom metadata field in a PDF using PdfFileInfo, then read all cust... |
| [add-custom-xmp-metadata-report](./add-custom-xmp-metadata-report.cs) | Add Custom Metadata and Generate PDF Metadata Report | `PdfFileInfo`, `SetMetaInfo`, `PdfXmpMetadata` | Demonstrates how to add a custom metadata entry to a PDF using PdfFileInfo and then enumerate all... |
| [add-custom-xmp-metadata-to-pdf__v10](./add-custom-xmp-metadata-to-pdf__v10.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind a PDF to a PdfXmpMetadata object, register a custom namespace, add a new... |
| [add-custom-xmp-metadata-to-pdf__v11](./add-custom-xmp-metadata-to-pdf__v11.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF with PdfXmpMetadata, register a custom namespace, add a new XMP property,... |
| [add-custom-xmp-metadata-to-pdf__v12](./add-custom-xmp-metadata-to-pdf__v12.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind a PDF to a PdfXmpMetadata object, register a custom namespace, add a new... |
| [add-custom-xmp-metadata-to-pdf__v13](./add-custom-xmp-metadata-to-pdf__v13.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind a PDF to the XMP metadata handler, register a custom namespace, add a ne... |
| [add-custom-xmp-metadata-to-pdf__v14](./add-custom-xmp-metadata-to-pdf__v14.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind XMP metadata to a PDF, register a custom namespace, add a new metadata p... |
| [add-custom-xmp-metadata-to-pdf__v15](./add-custom-xmp-metadata-to-pdf__v15.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Loads a PDF, binds an XMP metadata handler, registers a custom namespace, adds two custom XMP pro... |
| [add-custom-xmp-metadata-to-pdf__v16](./add-custom-xmp-metadata-to-pdf__v16.cs) | Add Two XMP Metadata Properties to a PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind an existing PDF, register a namespace, add two XMP metadata fields, and ... |
| [add-custom-xmp-metadata-to-pdf__v17](./add-custom-xmp-metadata-to-pdf__v17.cs) | Add Custom XMP Metadata to PDF using Aspose.Pdf.Facades | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind a PDF with Aspose.Pdf.Facades, register a custom XMP namespace, add and ... |
| [add-custom-xmp-metadata-to-pdf__v18](./add-custom-xmp-metadata-to-pdf__v18.cs) | Add Custom XMP Metadata to PDF and Save | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF to the XMP metadata handler, register a custom namespace, add and retriev... |
| [add-custom-xmp-metadata-to-pdf__v19](./add-custom-xmp-metadata-to-pdf__v19.cs) | Add Custom XMP Metadata to PDF using PdfXmpMetadata | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind an existing PDF, register a custom namespace, add and retrieve XMP metad... |
| [add-custom-xmp-metadata-to-pdf__v2](./add-custom-xmp-metadata-to-pdf__v2.cs) | Add Custom XMP Metadata to a PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind a PDF to the XMP metadata handler, register a custom namespace, add cust... |
| [add-custom-xmp-metadata-to-pdf__v20](./add-custom-xmp-metadata-to-pdf__v20.cs) | Add and Retrieve XMP Metadata in PDF | `PdfXmpMetadata`, `BindPdf`, `Add` | Shows how to bind a PDF to the PdfXmpMetadata facade, add custom XMP properties, save the updated... |
| [add-custom-xmp-metadata-to-pdf__v21](./add-custom-xmp-metadata-to-pdf__v21.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF to PdfXmpMetadata, register a custom namespace, add and read XMP metadata... |
| [add-custom-xmp-metadata-to-pdf__v22](./add-custom-xmp-metadata-to-pdf__v22.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF to PdfXmpMetadata, register a custom namespace, add and read XMP metadata... |
| [add-custom-xmp-metadata-to-pdf__v3](./add-custom-xmp-metadata-to-pdf__v3.cs) | Add Custom XMP Metadata to PDF | `BindPdf`, `RegisterNamespaceURI`, `Add` | Shows how to load a PDF, register a custom XMP namespace, add custom XMP properties, enumerate al... |
| [add-custom-xmp-metadata-to-pdf__v4](./add-custom-xmp-metadata-to-pdf__v4.cs) | Add Custom XMP Metadata to PDF and Export | `Document`, `Metadata`, `RegisterNamespaceUri` | Demonstrates how to register a custom XMP namespace, add a custom property to a PDF's metadata, s... |
| ... | | | *and 133 more files* |

## Category Statistics
- Total examples: 163

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-metadata patterns

<!-- AUTOGENERATED:START -->
Updated: 2027-01-01 | Run: `20270101_003347_108b4f`
<!-- AUTOGENERATED:END -->
