---
name: attachments
description: C# examples for attachments using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - attachments

> **Attachments** in PDF using C# / .NET -- **48** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **attachments** category.
This folder contains standalone C# examples for attachments operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **attachments**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (48/48 files) ← category-specific
- `using Aspose.Pdf.Annotations;` (4/48 files)
- `using Aspose.Pdf.Text;` (2/48 files)
- `using System;` (48/48 files)
- `using System.IO;` (48/48 files)
- `using System.Collections.Generic;` (4/48 files)
- `using System.Text;` (2/48 files)
- `using System.Text.Json;` (2/48 files)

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
| [add-and-retrieve-file-attachment](./add-and-retrieve-file-attachment.cs) | Add File Attachment to PDF and Extract It | `Document`, `FileSpecification`, `Save` | Demonstrates loading a PDF, embedding a file as an attachment using FileSpecification, saving the... |
| [add-attachment-from-memory-stream-to-pdf](./add-attachment-from-memory-stream-to-pdf.cs) | Add Attachment to PDF from Memory Stream | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates loading a PDF, creating a file attachment from a memory stream, adding it to the doc... |
| [add-attachment-to-pdf-from-stream](./add-attachment-to-pdf-from-stream.cs) | Add File Attachment to PDF from Stream | `Document`, `FileSpecification`, `EmbeddedFiles` | Shows how to load a PDF, create a file attachment from a stream with a custom name and descriptio... |
| [add-attachment-to-pdf-from-stream__v2](./add-attachment-to-pdf-from-stream__v2.cs) | Add Attachment to PDF from Stream and Verify Embedded Files | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates how to embed a file into a PDF using a memory stream, set a custom description, save... |
| [add-attachments-and-export-descriptions-to-csv](./add-attachments-and-export-descriptions-to-csv.cs) | Add Attachments to PDF and Export Attachment List to CSV | `Document`, `FileSpecification`, `EmbeddedFilesCollection` | Demonstrates how to embed files into a PDF using Aspose.Pdf, enumerate the embedded attachments, ... |
| [add-file-attachment-and-export-metadata](./add-file-attachment-and-export-metadata.cs) | Add File Attachment to PDF and Export Attachment Metadata to... | `Document`, `FileSpecification`, `Params` | The example opens an existing PDF, embeds a file as an attachment using Aspose.Pdf, then reads th... |
| [add-file-attachment-and-retrieve-description](./add-file-attachment-and-retrieve-description.cs) | Add File Attachment to PDF and Extract Its Description | `Document`, `FileSpecification`, `Add` | Demonstrates how to embed a file into a PDF using Aspose.Pdf, retrieve the attachment's descripti... |
| [add-file-attachment-and-retrieve-name](./add-file-attachment-and-retrieve-name.cs) | Add Embedded File Attachment and Retrieve Its Name from PDF | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates loading a PDF, embedding a file as an attachment with a description, retrieving the ... |
| [add-file-attachment-annotation__v2](./add-file-attachment-annotation__v2.cs) | Add File Attachment with Long Description to PDF | `Document`, `FileSpecification`, `EmbeddedFiles` | Shows how to open an existing PDF, create a FileSpecification with an extensive description, embe... |
| [add-file-attachment-to-pdf-and-verify-embedded-fil...](./add-file-attachment-to-pdf-and-verify-embedded-files.cs) | Add File Attachment to PDF and Verify Count | `Document`, `FileSpecification`, `Save` | Demonstrates opening an existing PDF, attaching a file using FileSpecification, saving the docume... |
| [add-file-attachment-to-pdf__v6](./add-file-attachment-to-pdf__v6.cs) | Add File Attachment to PDF using Aspose.Pdf | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates loading a PDF, creating a FileSpecification for an external file, adding it to the d... |
| [add-file-attachment-to-pdf__v7](./add-file-attachment-to-pdf__v7.cs) | Add File Attachment to PDF | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates how to open an existing PDF, embed a file as an attachment with a description, and s... |
| [add-file-attachment-with-unicode-name-to-pdf](./add-file-attachment-with-unicode-name-to-pdf.cs) | Add File Attachment with Unicode Name to PDF | `Document`, `FileSpecification`, `EmbeddedFiles` | Shows how to load an existing PDF, embed a file as an attachment with a Unicode name, read the Un... |
| [add-file-attachments-to-pdf](./add-file-attachments-to-pdf.cs) | Add Multiple File Attachments to a PDF | `Document`, `FileSpecification`, `Add` | Demonstrates how to load an existing PDF with Aspose.Pdf, embed two different files as attachment... |
| [add-multiple-attachments-unique-extraction](./add-multiple-attachments-unique-extraction.cs) | Add Multiple Identical Attachments and Extract with Unique N... | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates how to embed the same file multiple times in a PDF using Aspose.Pdf and then extract... |
| [add-multiple-file-attachments-to-pdf](./add-multiple-file-attachments-to-pdf.cs) | Add Multiple File Attachments to a PDF | `Document`, `FileSpecification`, `EmbeddedFilesCollection` | Demonstrates loading a PDF with Aspose.Pdf, attaching two files using FileSpecification, and savi... |
| [add-pdf-attachments-and-list](./add-pdf-attachments-and-list.cs) | Add Embedded File Attachments to PDF from Streams | `Document`, `Save`, `EmbeddedFiles` | Demonstrates loading a PDF, embedding three files from in‑memory streams as attachments, saving t... |
| [add-pdf-attachments-and-save-descriptions](./add-pdf-attachments-and-save-descriptions.cs) | Add Attachments to PDF and Export Their Descriptions | `Document`, `FileSpecification`, `EmbeddedFiles` | The example loads a PDF, embeds two files as attachments with descriptions, saves the modified PD... |
| [add-stream-attachment-with-description](./add-stream-attachment-with-description.cs) | Add Stream Attachment to PDF and Save Its Description | `Document`, `FileSpecification`, `Save` | Shows how to load a PDF, embed a file as a stream attachment with a description, save the updated... |
| [add-unicode-attachment-to-pdf](./add-unicode-attachment-to-pdf.cs) | Add Unicode Attachment to PDF | `Document`, `FileSpecification`, `EmbeddedFiles` | Shows how to embed a file with a Unicode filename into a PDF using Aspose.Pdf's FileSpecification... |
| [add-unicode-attachment-to-pdf__v2](./add-unicode-attachment-to-pdf__v2.cs) | Add Unicode Attachment to PDF and Verify Name Preservation | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates how to attach a file with a Unicode filename to a PDF using Aspose.Pdf, save the doc... |
| [add-unicode-attachment-to-pdf__v3](./add-unicode-attachment-to-pdf__v3.cs) | Add Unicode-Named Attachment to PDF and Verify | `Document`, `FileSpecification`, `Add` | Demonstrates how to embed a file with a Unicode name into a PDF using Aspose.Pdf, save the docume... |
| [calculate-total-attachment-size](./calculate-total-attachment-size.cs) | Calculate Total Size of PDF Attachments | `Document`, `FileSpecification`, `Params` | Loads a PDF, iterates through all embedded file attachments, sums their sizes, and writes the tot... |
| [count-embedded-file-attachments](./count-embedded-file-attachments.cs) | Count Embedded File Attachments in a PDF | `Document`, `ctor(string)`, `Page` | Loads a PDF, iterates through each page's annotations, and counts how many FileAttachmentAnnotati... |
| [count-embedded-file-attachments__v2](./count-embedded-file-attachments__v2.cs) | Count PDF Attachments and Generate Report | `Document`, `EmbeddedFiles`, `EmbeddedFileCollection` | Loads a PDF, enumerates its embedded file attachments, counts them, and writes the total number t... |
| [count-pdf-attachments](./count-pdf-attachments.cs) | Count PDF Attachments and Save to Text File | `Document`, `EmbeddedFiles`, `EmbeddedFilesCollection` | Demonstrates loading a PDF with Aspose.Pdf, enumerating its embedded file attachments, counting t... |
| [create-pdf-with-multiple-attachments](./create-pdf-with-multiple-attachments.cs) | Create PDF with Multiple Attachments | `Document`, `Page`, `TextFragment` | Shows how to generate a PDF, embed three files each with its own description, and save the docume... |
| [delete-and-add-pdf-attachments](./delete-and-add-pdf-attachments.cs) | Remove Existing Attachments and Add New File Attachments to ... | `Document`, `FileSpecification`, `Delete` | Loads a PDF, deletes all embedded file attachments, adds three new attachments each with a unique... |
| [delete-attachments-add-file-attachment](./delete-attachments-add-file-attachment.cs) | Delete All Attachments and Add a New File Attachment to PDF | `Document`, `EmbeddedFiles`, `Delete` | Demonstrates how to load a PDF, remove all existing embedded file attachments, add a new file att... |
| [embed-file-with-special-char-description](./embed-file-with-special-char-description.cs) | Embed File with Special Characters in Description and Verify... | `Document`, `FileSpecification`, `EmbeddedFilesCollection` | The example shows how to embed a file into a PDF using Aspose.Pdf, assign a description containin... |
| ... | | | *and 18 more files* |

## Category Statistics
- Total examples: 48

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Document`
- `Aspose.Pdf.EmbeddedFileCollection`
- `Aspose.Pdf.EmbeddedFilesCollection`
- `Aspose.Pdf.Facades.PdfContentEditor`
- `Aspose.Pdf.FileEncoding`
- `Aspose.Pdf.FileSpecification`
- `Aspose.Pdf.FileSpecification.Params`
- `Aspose.Pdf.FileSpecificationParams`
- `PdfContentEditor.AddDocumentAttachment`
- `PdfContentEditor.BindPdf`
- `PdfContentEditor.Save`

### Rules
- Create a {attachment_file} FileSpecification with a {string_literal} description and add it to {doc}.EmbeddedFiles via the Add method to embed the file in the PDF.
- After modifying the attachment collection, persist changes by calling {doc}.Save({output_pdf}).
- Bind a PDF document with PdfContentEditor.BindPdf({input_pdf}) before performing any edit operations.
- Add a file attachment using PdfContentEditor.AddDocumentAttachment({attachment_file}, {string_literal}) where the second argument is the attachment description.
- Persist the changes by calling PdfContentEditor.Save({output_pdf}).

### Warnings
- The EmbeddedFiles collection is lazily instantiated; ensure {doc}.EmbeddedFiles is not null before adding.
- FileSpecification constructor expects the source file to exist on disk.
- AddDocumentAttachment only supports attaching external files; other attachment types are not covered in this example.
- The example assumes the PDF contains an EmbeddedFiles collection; calling Delete() on an empty collection is safe but may be unnecessary.
- The source file referenced in the FileSpecification must exist on disk; otherwise an exception will be thrown.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for attachments patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-18 | Run: `20261218_015002_0f190f`
<!-- AUTOGENERATED:END -->
