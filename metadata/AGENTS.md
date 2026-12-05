---
name: metadata
description: C# examples for metadata using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - metadata

> **Metadata** in PDF using C# / .NET -- **88** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **metadata** category.
This folder contains standalone C# examples for metadata operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **metadata**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (88/88 files) ← category-specific
- `using System;` (88/88 files)
- `using System.IO;` (71/88 files)
- `using System.Text;` (8/88 files)
- `using System.Collections.Generic;` (5/88 files)
- `using System.Linq;` (5/88 files)
- `using System.Xml.Linq;` (5/88 files)
- `using System.Text.Json;` (1/88 files)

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
| [add-custom-audit-metadata-to-pdf](./add-custom-audit-metadata-to-pdf.cs) | Add Custom Audit Metadata to PDF | `Document`, `DocumentInfo`, `Save` | Demonstrates how to add a custom metadata entry with an "audit" prefix to a PDF using Aspose.Pdf ... |
| [add-custom-metadata-namespace-to-pdf](./add-custom-metadata-namespace-to-pdf.cs) | Insert Custom Metadata Namespace into PDF | `Document`, `Add`, `RegisterNamespaceUri` | Demonstrates how to register a custom XML namespace, add a custom metadata property using that na... |
| [add-custom-metadata-to-pdf__v9](./add-custom-metadata-to-pdf__v9.cs) | Add Custom Metadata to PDF | `Document`, `DocumentInfo`, `this[string] (setter)` | Demonstrates inserting custom metadata entries under a custom prefix in a PDF and saving the upda... |
| [add-custom-xmp-metadata-deadline](./add-custom-xmp-metadata-deadline.cs) | Add Custom XMP Metadata (proj:deadline) to PDF | `Document`, `Pages`, `Metadata` | Demonstrates how to register a custom XMP namespace, add a custom property (proj:deadline) and sa... |
| [add-custom-xmp-metadata-department](./add-custom-xmp-metadata-department.cs) | Add Custom XMP Metadata (Department) to PDF | `Document`, `Add`, `RegisterNamespaceUri` | Demonstrates how to register a custom XMP namespace and add a custom property (myNs:department="F... |
| [add-custom-xmp-metadata-entry-to-pdf](./add-custom-xmp-metadata-entry-to-pdf.cs) | Add Custom XMP Metadata Entry to PDF | `Document`, `Add`, `RegisterNamespaceUri` | Demonstrates how to register a custom XMP namespace, add a custom property (dept:code="FIN") to a... |
| [add-custom-xmp-metadata-entry-to-pdf__v2](./add-custom-xmp-metadata-entry-to-pdf__v2.cs) | Add Custom XMP Metadata Entry to PDF | `Document`, `Metadata`, `RegisterNamespaceUri` | Demonstrates how to register a custom namespace and add a custom XMP property to a PDF using Aspo... |
| [add-custom-xmp-metadata-entry-to-pdf__v3](./add-custom-xmp-metadata-entry-to-pdf__v3.cs) | Add Custom XMP Metadata Entry to PDF | `Document`, `Metadata`, `RegisterNamespaceUri` | Demonstrates how to register a custom XMP namespace and add a custom XMP property to a PDF docume... |
| [add-custom-xmp-metadata-entry-to-pdf__v4](./add-custom-xmp-metadata-entry-to-pdf__v4.cs) | Add Custom XMP Metadata Entry to PDF | `Document`, `Add`, `RegisterNamespaceUri` | Demonstrates how to register a custom namespace and add a custom XMP metadata entry (proj:owner) ... |
| [add-custom-xmp-metadata-entry-to-pdf__v5](./add-custom-xmp-metadata-entry-to-pdf__v5.cs) | Add Custom XMP Metadata Entry to PDF | `Document`, `Metadata`, `RegisterNamespaceUri` | Shows how to register a custom XMP namespace, add a version property to a PDF's metadata, and sav... |
| [add-custom-xmp-metadata-finance-budget](./add-custom-xmp-metadata-finance-budget.cs) | Add Custom XMP Metadata (finance:budget) to PDF | `Document`, `Add`, `RegisterNamespaceUri` | Demonstrates how to register a custom XMP namespace, set a custom XMP property (finance:budget), ... |
| [add-custom-xmp-metadata-to-pdf__v23](./add-custom-xmp-metadata-to-pdf__v23.cs) | Add Custom XMP Metadata to PDF | `Document`, `Metadata`, `RegisterNamespaceUri` | Shows how to register a custom namespace and add XMP metadata entries (proj:id, proj:phase, proj:... |
| [add-custom-xmp-metadata-to-pdf__v24](./add-custom-xmp-metadata-to-pdf__v24.cs) | Add Custom XMP Metadata Entry to PDF | `Document`, `Add`, `RegisterNamespaceUri` | Shows how to register a custom namespace and add a custom XMP metadata entry (proj:budget) to a P... |
| [add-custom-xmp-metadata-to-pdf__v25](./add-custom-xmp-metadata-to-pdf__v25.cs) | Add Custom XMP Metadata to PDF | `Document`, `Metadata`, `RegisterNamespaceUri` | Demonstrates registering a custom namespace, adding an XMP property (hr:policy="Leave") to a PDF,... |
| [add-custom-xmp-metadata-to-pdf__v26](./add-custom-xmp-metadata-to-pdf__v26.cs) | Add Custom XMP Metadata to PDF | `Document`, `Metadata`, `RegisterNamespaceUri` | Demonstrates how to register a custom XMP namespace, add a custom property (myNs:reviewStatus="Pe... |
| [append-reviewed-to-pdf-creator](./append-reviewed-to-pdf-creator.cs) | Append "(Reviewed)" to PDF Creator Metadata | `Document`, `DocumentInfo`, `Creator` | Demonstrates how to read the existing Creator value from a PDF, append a "(Reviewed)" suffix, upd... |
| [clear-custom-xmp-entries](./clear-custom-xmp-entries.cs) | Clear Custom XMP Entries by Namespace Prefix | `Document`, `GetXmpMetadata`, `SetXmpMetadata` | Loads a PDF, extracts its XMP metadata, removes all custom entries that use a specified namespace... |
| [clear-pdf-keywords-metadata](./clear-pdf-keywords-metadata.cs) | Clear PDF Keywords Metadata and Verify | `Document`, `DocumentInfo`, `Info` | Demonstrates how to remove the Keywords metadata from a PDF using Aspose.Pdf, save the updated do... |
| [combine-pdf-author-xmp-creator](./combine-pdf-author-xmp-creator.cs) | Combine PDF Author and XMP Creator Metadata | `Document`, `DocumentInfo`, `Metadata` | Opens a PDF, extracts the standard Author property and the XMP dc:creator values, merges them int... |
| [convert-pdf-to-pdf-2-0-extract-xmp](./convert-pdf-to-pdf-2-0-extract-xmp.cs) | Convert PDF to PDF 2.0 and Extract XMP Metadata | `Document`, `Convert`, `Save` | Demonstrates converting a PDF with deprecated Info fields to PDF 2.0 while preserving metadata, a... |
| [copy-pdf-subject-to-xmp-custom-property](./copy-pdf-subject-to-xmp-custom-property.cs) | Copy PDF Subject to XMP Custom Property | `Document`, `Info`, `Metadata` | Demonstrates how to read the Subject from a PDF's Info dictionary, store it as a custom XMP metad... |
| [copy-xmp-custom-entry-to-pdf-title](./copy-xmp-custom-entry-to-pdf-title.cs) | Copy XMP Custom Entry to PDF Title | `Document`, `Metadata`, `XmpValue` | Loads a PDF, reads a custom XMP metadata entry named "proj:id", copies its value to the document'... |
| [copy-xmp-title-to-pdf](./copy-xmp-title-to-pdf.cs) | Copy XMP dc:title to PDF Document Title | `Document`, `XmpValue`, `Metadata` | Shows how to read the XMP dc:title metadata from a PDF, assign it to the document's Info.Title pr... |
| [create-full-metadata-xml-report](./create-full-metadata-xml-report.cs) | Create Full Metadata XML Report for PDF | `Document`, `DocumentInfo`, `GetXmpMetadata` | The example loads a PDF, extracts both standard document information and embedded XMP metadata, a... |
| [duplicate-author-into-xmp-dc-creator](./duplicate-author-into-xmp-dc-creator.cs) | Duplicate PDF Author into XMP dc:creator | `Document`, `Info`, `Metadata` | Loads a PDF, reads the document's Author from the Info dictionary, copies it into the XMP Dublin ... |
| [export-pdf-document-info-to-csv](./export-pdf-document-info-to-csv.cs) | Export PDF Document Info to CSV | `Document`, `DocumentInfo`, `Title` | Shows how to read a PDF's metadata using Aspose.Pdf's DocumentInfo object and write the extracted... |
| [export-pdf-metadata-to-json__v2](./export-pdf-metadata-to-json__v2.cs) | Export PDF Document Metadata to JSON | `Document`, `DocumentInfo`, `Author` | Loads a PDF file with Aspose.Pdf, extracts all standard and custom document information fields, a... |
| [export-pdf-modification-date](./export-pdf-modification-date.cs) | Export PDF Modification Date to Text File | `Document`, `DocumentInfo`, `Info` | Loads a PDF using Aspose.Pdf, reads the ModDate from the document's Info dictionary, and writes t... |
| [export-xmp-metadata-to-csv](./export-xmp-metadata-to-csv.cs) | Export XMP Metadata to CSV | `Document`, `GetXmpMetadata` | The example loads a PDF with Aspose.Pdf, extracts its XMP metadata packet, parses the XML and wri... |
| [extract-dc-creator-from-pdf-xmp](./extract-dc-creator-from-pdf-xmp.cs) | Extract dc:creator from PDF XMP Metadata | `Document`, `GetXmpMetadata` | Demonstrates how to read the XMP packet from a PDF using Aspose.Pdf, parse the Dublin Core creato... |
| ... | | | *and 58 more files* |

## Category Statistics
- Total examples: 88

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for metadata patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-05 | Run: `20261205_035500_9ff9dd`
<!-- AUTOGENERATED:END -->
