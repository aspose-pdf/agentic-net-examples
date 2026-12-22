---
name: facades-attachments
description: C# examples for facades-attachments using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-attachments

> **Facades attachments** in PDF using C# / .NET -- **24** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-attachments** category.
This folder contains standalone C# examples for facades-attachments operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-attachments**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (22/24 files) ← category-specific
- `using Aspose.Pdf.Facades;` (6/24 files)
- `using System;` (24/24 files)
- `using System.IO;` (24/24 files)
- `using System.Text;` (3/24 files)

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
| [add-and-delete-pdf-file-attachments](./add-and-delete-pdf-file-attachments.cs) | Add and Remove File Attachments in a PDF | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates loading a PDF, attaching multiple files using FileSpecification, removing all embedd... |
| [add-attachment-to-pdf-and-list-embedded-files](./add-attachment-to-pdf-and-list-embedded-files.cs) | Add File Attachment to PDF and List Embedded Files | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates how to open a PDF, attach a file using a FileSpecification, enumerate all embedded f... |
| [add-attachment-to-pdf](./add-attachment-to-pdf.cs) | Add File Attachment to PDF using Aspose.Pdf | `Document`, `FileSpecification`, `EmbeddedFiles` | Shows how to load a PDF, create a FileSpecification from a stream, add it to the document's Embed... |
| [add-file-attachment-to-pdf-and-list-embedded-files](./add-file-attachment-to-pdf-and-list-embedded-files.cs) | Add Stream Attachment to PDF and List Embedded Files | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates how to embed a file from a memory stream into a PDF using Aspose.Pdf, enumerate the ... |
| [add-file-attachment-to-pdf__v10](./add-file-attachment-to-pdf__v10.cs) | Add File Attachment to PDF and Verify Embedded Files | `Document`, `BindPdf`, `Save` | Demonstrates how to bind a PDF to PdfContentEditor, add a file attachment via the EmbeddedFiles c... |
| [add-file-attachment-to-pdf__v11](./add-file-attachment-to-pdf__v11.cs) | Add File Attachment to PDF Using Aspose.Pdf | `Document`, `FileSpecification`, `Contents` | Demonstrates loading a PDF, creating a file specification from a stream, attaching it to the docu... |
| [add-file-attachment-to-pdf__v8](./add-file-attachment-to-pdf__v8.cs) | Add File Attachment to PDF using Aspose.Pdf | `Document`, `FileSpecification`, `EmbeddedFiles` | Shows how to embed an external file into a PDF document and save the modified PDF with Aspose.Pdf. |
| [add-file-attachment-to-pdf__v9](./add-file-attachment-to-pdf__v9.cs) | Add File Attachment to PDF using Aspose.Pdf | `Document`, `FileSpecification`, `Add` | Shows how to load a PDF, create a file specification with a description, embed the file as an att... |
| [add-file-attachments-to-pdf__v2](./add-file-attachments-to-pdf__v2.cs) | Add File Attachments to PDF from Streams | `Document`, `FileSpecification`, `EmbeddedFiles` | Shows how to load a PDF, create FileSpecification objects from file streams with distinct descrip... |
| [add-multiple-attachments-to-pdf__v2](./add-multiple-attachments-to-pdf__v2.cs) | Add Multiple Attachments to PDF | `Document`, `FileSpecification`, `EmbeddedFiles` | Loads a PDF, embeds several files as attachments, and saves the updated document. |
| [add-multiple-attachments-to-pdf__v3](./add-multiple-attachments-to-pdf__v3.cs) | Add Multiple Attachments to PDF using Aspose.Pdf | `Document`, `FileSpecification`, `EmbeddedFiles` | Demonstrates opening an existing PDF, embedding three files from streams as attachments, and savi... |
| [add-multiple-file-attachments-to-pdf__v2](./add-multiple-file-attachments-to-pdf__v2.cs) | Add Multiple File Attachments to a PDF | `Document`, `FileSpecification`, `EmbeddedFiles` | Shows how to load a PDF, embed several external files as attachments, and save the updated docume... |
| [add-multiple-stream-attachments-to-pdf](./add-multiple-stream-attachments-to-pdf.cs) | Add Stream Attachments to PDF and List Embedded Files | `Document`, `FileSpecification`, `EmbeddedFiles` | The example opens an existing PDF, embeds five text files as stream attachments, saves the docume... |
| [delete-attachments-add-new-files](./delete-attachments-add-new-files.cs) | Refresh PDF Attachments by Deleting and Adding Files | `PdfContentEditor`, `BindPdf`, `DeleteAttachments` | Demonstrates how to remove all existing attachments from a PDF using PdfContentEditor, then add n... |
| [delete-attachments-add-new-pdf-attachments](./delete-attachments-add-new-pdf-attachments.cs) | Remove All Attachments and Add New Files to PDF | `PdfContentEditor`, `BindPdf`, `DeleteAttachments` | Demonstrates how to delete every existing attachment from a PDF using PdfContentEditor, then add ... |
| [manage-pdf-attachments-with-pdfcontenteditor](./manage-pdf-attachments-with-pdfcontenteditor.cs) | Delete Existing Attachments and Add a Stream Attachment to P... | `Document`, `Delete`, `Add` | The example loads a PDF, removes all embedded file attachments, creates a new attachment from a m... |
| [manage-pdf-attachments-with-pdfcontenteditor__v2](./manage-pdf-attachments-with-pdfcontenteditor__v2.cs) | Add and Remove File Attachments in a PDF | `Document`, `FileSpecification`, `Add` | Shows how to add file attachments to a PDF using Aspose.Pdf, then delete all embedded files and s... |
| [remove-all-attachments-from-pdf__v3](./remove-all-attachments-from-pdf__v3.cs) | Remove All Attachments from PDF | `Document`, `EmbeddedFiles`, `EmbeddedFileCollection` | Shows how to load a PDF, iterate through its embedded file attachments, delete each one, and save... |
| [remove-all-attachments-from-pdf__v4](./remove-all-attachments-from-pdf__v4.cs) | Remove All Attachments from a PDF | `PdfContentEditor`, `BindPdf`, `DeleteAttachments` | Demonstrates how to open a PDF with PdfContentEditor, delete all embedded attachments, and save t... |
| [remove-all-attachments-from-pdf__v5](./remove-all-attachments-from-pdf__v5.cs) | Remove All Attachments from a PDF | `PdfContentEditor`, `BindPdf`, `DeleteAttachments` | Shows how to open a PDF with Aspose.Pdf.Facades.PdfContentEditor, delete every embedded attachmen... |
| [remove-and-add-pdf-attachments](./remove-and-add-pdf-attachments.cs) | Remove Existing Attachments and Add New Stream Attachments t... | `Document`, `FileSpecification`, `Add` | Demonstrates loading a PDF, clearing any embedded file attachments, and adding two new attachment... |
| [remove-pdf-attachment](./remove-pdf-attachment.cs) | Remove PDF Attachment Using Aspose.Pdf | `Document`, `EmbeddedFiles`, `Delete` | Shows how to load a PDF, check for embedded files, delete the first attachment, and save the clea... |
| [replace-pdf-attachments-with-new-file](./replace-pdf-attachments-with-new-file.cs) | Remove Existing Attachments and Add a New File Attachment | `Document`, `BindPdf`, `Save` | Loads a PDF, deletes all embedded file attachments, adds a new attachment, and saves the updated ... |
| [replace-pdf-attachments-with-new-files](./replace-pdf-attachments-with-new-files.cs) | Remove Existing Attachments and Add New File Attachments to ... | `Document`, `FileSpecification`, `EmbeddedFileCollection` | The example loads a PDF, deletes all embedded file attachments, adds three new file attachments, ... |

## Category Statistics
- Total examples: 24

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Facades.PdfContentEditor`
- `Aspose.Pdf.Facades.PdfContentEditor.BindPdf`
- `Aspose.Pdf.Facades.PdfContentEditor.DeleteAttachments`
- `Aspose.Pdf.Facades.PdfContentEditor.Save`
- `Aspose.Pdf.Facades.PdfExtractor`
- `Aspose.Pdf.Facades.PdfExtractor.BindPdf(string)`
- `Aspose.Pdf.Facades.PdfExtractor.ExtractAttachment()`
- `Aspose.Pdf.Facades.PdfExtractor.GetAttachment(string)`

### Rules
- Bind the target PDF with PdfContentEditor.BindPdf({input_pdf}) before performing any modifications.
- Add a document attachment using PdfContentEditor.AddDocumentAttachment({attachment_stream}, {attachment_name}, {attachment_description}) where the stream can be a FileStream or MemoryStream.
- Save the modified PDF with PdfContentEditor.Save({output_pdf}) after adding the attachment.
- Load a PDF document by calling PdfContentEditor.BindPdf({input_pdf}).
- Remove every attachment in the loaded document with PdfContentEditor.DeleteAttachments().

### Warnings
- The example assumes the input PDF and attachment files exist at the specified paths and that the stream remains open until Save is called.
- GetAttachNames returns a non‑generic IList; callers should cast elements to string.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-attachments patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-22 | Run: `20261222_015258_1740fc`
<!-- AUTOGENERATED:END -->
