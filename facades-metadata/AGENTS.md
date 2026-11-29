---
name: facades-metadata
description: C# examples for facades-metadata using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-metadata

> **Facades metadata** in PDF using C# / .NET -- **163** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-metadata** category.
This folder contains standalone C# examples for facades-metadata operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-metadata**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (156/163 files) ← category-specific
- `using Aspose.Pdf;` (65/163 files)
- `using Aspose.Pdf.LogicalStructure;` (1/163 files)
- `using Aspose.Pdf.Tagged;` (1/163 files)
- `using Aspose.Pdf.Text;` (1/163 files)
- `using System;` (163/163 files)
- `using System.IO;` (163/163 files)
- `using System.Text;` (17/163 files)
- `using System.Collections.Generic;` (14/163 files)
- `using System.Xml.Linq;` (10/163 files)
- `using System.Text.Json;` (7/163 files)
- `using System.Linq;` (5/163 files)
- `using System.Reflection;` (2/163 files)
- `using System.Threading.Tasks;` (2/163 files)
- `using System.Xml;` (2/163 files)
- `using System.Collections;` (1/163 files)
- `using System.Globalization;` (1/163 files)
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
| [add-and-retrieve-custom-pdf-metadata](./add-and-retrieve-custom-pdf-metadata.cs) | Add and Retrieve Custom PDF Metadata (Owner) | `PdfFileInfo`, `SetMetaInfo`, `GetMetaInfo` | Demonstrates loading a PDF with PdfFileInfo, adding a custom metadata entry, retrieving it, and s... |
| [add-custom-metadata-field-to-pdf](./add-custom-metadata-field-to-pdf.cs) | Update PDF Metadata with a Version Field | `PdfFileInfo`, `SetMetaInfo`, `Save` | Loads an existing PDF, adds or updates a custom metadata entry named "Version" while preserving a... |
| [add-custom-metadata-reviewedby-to-pdf](./add-custom-metadata-reviewedby-to-pdf.cs) | Add Custom 'ReviewedBy' Metadata to PDF | `PdfFileInfo`, `SetMetaInfo`, `Save` | Shows how to add a custom metadata field named "ReviewedBy" to a PDF using Aspose.Pdf.Facades Pdf... |
| [add-custom-metadata-to-pdf-export-header-json](./add-custom-metadata-to-pdf-export-header-json.cs) | Add Custom Metadata to PDF and Export Header to JSON | `PdfFileInfo`, `BindPdf`, `SetMetaInfo` | The example demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, add a custom meta... |
| [add-custom-metadata-to-pdf-export-json](./add-custom-metadata-to-pdf-export-json.cs) | Add Custom Metadata to PDF and Export as JSON | `PdfFileInfo`, `Header`, `Save` | Demonstrates loading a PDF with PdfFileInfo, adding custom metadata entries to the Header hashtab... |
| [add-custom-metadata-to-pdf](./add-custom-metadata-to-pdf.cs) | Add Custom Metadata to PDF using PdfFileInfo | `PdfFileInfo`, `SetMetaInfo`, `Save` | Demonstrates how to add a custom metadata entry to a PDF file with Aspose.Pdf.Facades PdfFileInfo... |
| [add-custom-metadata-to-pdf__v2](./add-custom-metadata-to-pdf__v2.cs) | Add Custom Metadata to PDF using PdfFileInfo | `PdfFileInfo`, `SetMetaInfo`, `Save` | Demonstrates loading a PDF with PdfFileInfo, adding a custom metadata entry, and saving the updat... |
| [add-custom-metadata-to-pdf__v3](./add-custom-metadata-to-pdf__v3.cs) | Add Custom Metadata to PDF using PdfFileInfo | `PdfFileInfo`, `SetMetaInfo`, `Save` | Demonstrates loading a PDF with PdfFileInfo, adding custom metadata entries, and saving the updat... |
| [add-custom-metadata-to-pdf__v4](./add-custom-metadata-to-pdf__v4.cs) | Add Custom Metadata to PDF and Export to Text | `PdfFileInfo`, `BindPdf`, `SetMetaInfo` | Demonstrates how to load a PDF with PdfFileInfo, add a custom metadata entry, retrieve it, and wr... |
| [add-custom-metadata-to-pdf__v5](./add-custom-metadata-to-pdf__v5.cs) | Add Custom Metadata to PDF and Verify | `PdfFileInfo`, `SetMetaInfo`, `GetMetaInfo` | Demonstrates how to load a PDF with PdfFileInfo, add a custom metadata entry, retrieve it for ver... |
| [add-custom-metadata-to-pdf__v6](./add-custom-metadata-to-pdf__v6.cs) | Add Custom Metadata to PDF and Export to Text | `PdfFileInfo`, `SetMetaInfo`, `GetMetaInfo` | Loads a PDF with PdfFileInfo, sets a custom metadata entry "Department" to "R&D", saves the PDF, ... |
| [add-custom-metadata-to-pdf__v7](./add-custom-metadata-to-pdf__v7.cs) | Add Custom Metadata to PDF and Export to Text | `PdfFileInfo`, `SetMetaInfo`, `GetMetaInfo` | Demonstrates how to load a PDF with PdfFileInfo, set a custom metadata entry, retrieve all metada... |
| [add-custom-metadata-to-pdf__v8](./add-custom-metadata-to-pdf__v8.cs) | Add Custom Metadata to PDF and Export to Text | `PdfFileInfo`, `SetMetaInfo`, `GetMetaInfo` | Demonstrates loading a PDF with PdfFileInfo, adding or updating a custom metadata entry, retrievi... |
| [add-custom-xmp-metadata-report](./add-custom-xmp-metadata-report.cs) | Add Custom XMP Metadata and Create a PDF Report | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind a PDF to the XMP metadata facade, register a custom namespace, add a cus... |
| [add-custom-xmp-metadata-to-pdf__v10](./add-custom-xmp-metadata-to-pdf__v10.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind an existing PDF to the PdfXmpMetadata facade, register a custom namespac... |
| [add-custom-xmp-metadata-to-pdf__v11](./add-custom-xmp-metadata-to-pdf__v11.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF to a PdfXmpMetadata object, register a custom namespace, add or replace a... |
| [add-custom-xmp-metadata-to-pdf__v12](./add-custom-xmp-metadata-to-pdf__v12.cs) | Add Custom XMP Metadata to PDF | `Document`, `Metadata`, `RegisterNamespaceUri` | Shows how to load a PDF, register a custom XMP namespace, add a new XMP metadata property, and sa... |
| [add-custom-xmp-metadata-to-pdf__v13](./add-custom-xmp-metadata-to-pdf__v13.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF to PdfXmpMetadata, register a custom namespace, add a new XMP property, a... |
| [add-custom-xmp-metadata-to-pdf__v14](./add-custom-xmp-metadata-to-pdf__v14.cs) | Add Custom XMP Metadata to PDF using PdfXmpMetadata | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF with the PdfXmpMetadata facade, register a custom namespace, add or repla... |
| [add-custom-xmp-metadata-to-pdf__v15](./add-custom-xmp-metadata-to-pdf__v15.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF to a PdfXmpMetadata object, register a custom namespace, add two custom X... |
| [add-custom-xmp-metadata-to-pdf__v16](./add-custom-xmp-metadata-to-pdf__v16.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Loads a PDF, registers a custom XMP namespace, adds two custom metadata properties, and saves the... |
| [add-custom-xmp-metadata-to-pdf__v17](./add-custom-xmp-metadata-to-pdf__v17.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF with PdfXmpMetadata, register a custom XMP namespace, add and retrieve a ... |
| [add-custom-xmp-metadata-to-pdf__v18](./add-custom-xmp-metadata-to-pdf__v18.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF with PdfXmpMetadata, register a custom namespace, add and retrieve a cust... |
| [add-custom-xmp-metadata-to-pdf__v19](./add-custom-xmp-metadata-to-pdf__v19.cs) | Add Custom XMP Metadata to PDF and Retrieve It | `Document`, `PdfXmpMetadata`, `XmpValue` | Demonstrates how to bind XMP metadata to a PDF, register a custom namespace, add and retrieve cus... |
| [add-custom-xmp-metadata-to-pdf__v2](./add-custom-xmp-metadata-to-pdf__v2.cs) | Add Custom XMP Metadata to a PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind a PDF to the XMP metadata handler, register a custom namespace, add cust... |
| [add-custom-xmp-metadata-to-pdf__v20](./add-custom-xmp-metadata-to-pdf__v20.cs) | Add Custom XMP Metadata to a PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind XMP metadata to a PDF, register a custom namespace, add and retrieve cus... |
| [add-custom-xmp-metadata-to-pdf__v21](./add-custom-xmp-metadata-to-pdf__v21.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF, register a custom XMP namespace, add and retrieve custom metadata entrie... |
| [add-custom-xmp-metadata-to-pdf__v22](./add-custom-xmp-metadata-to-pdf__v22.cs) | Add Custom XMP Metadata to PDF using PdfXmpMetadata | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Loads a PDF, binds it to PdfXmpMetadata, registers a custom namespace, adds three XMP metadata en... |
| [add-custom-xmp-metadata-to-pdf__v3](./add-custom-xmp-metadata-to-pdf__v3.cs) | Add Custom XMP Metadata to PDF and List All Properties | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Demonstrates how to bind a PDF to Aspose.Pdf.Facades.PdfXmpMetadata, register a custom namespace,... |
| [add-custom-xmp-metadata-to-pdf__v4](./add-custom-xmp-metadata-to-pdf__v4.cs) | Add Custom XMP Metadata to PDF | `PdfXmpMetadata`, `BindPdf`, `RegisterNamespaceURI` | Shows how to bind a PDF, register a custom XMP namespace, add custom XMP entries, and export the ... |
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
Updated: 2026-11-29 | Run: `20261129_063156_dac6b8`
<!-- AUTOGENERATED:END -->
