// Remove All Attachments and Add New Files to PDF
//
// Demonstrates how to delete every existing attachment from a PDF using PdfContentEditor, then add
// new file attachments with the Document API and save the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string attachment1 = "file1.txt";
        const string attachment2 = "file2.jpg";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(attachment1))
        {
            Console.Error.WriteLine($"Attachment not found: {attachment1}");
            return;
        }
        if (!File.Exists(attachment2))
        {
            Console.Error.WriteLine($"Attachment not found: {attachment2}");
            return;
        }

        // -------------------------------------------------------------------
        // 1. Delete all existing attachments using PdfContentEditor.DeleteAttachments
        // -------------------------------------------------------------------
        // PdfContentEditor works on the file level, so we first create a temporary
        // PDF that has the attachments removed.
        string tempPdf = Path.GetTempFileName();
        using (var editor = new PdfContentEditor())
        {
            editor.BindPdf(inputPdf);
            editor.DeleteAttachments();
            editor.Save(tempPdf);
        }

        // -------------------------------------------------------------------
        // 2. Add the new attachments using the high‑level Document API
        // -------------------------------------------------------------------
        using (var pdfDoc = new Document(tempPdf))
        {
            AddAttachment(pdfDoc, attachment1);
            AddAttachment(pdfDoc, attachment2);
            pdfDoc.Save(outputPdf);
        }

        // Clean up the temporary file
        try { File.Delete(tempPdf); } catch { /* ignore */ }

        Console.WriteLine($"PDF saved with new attachments: {outputPdf}");
    }

    private static void AddAttachment(Document doc, string filePath)
    {
        // Create a FileSpecification that represents the attachment.
        var fileSpec = new FileSpecification(Path.GetFileName(filePath), "Attachment")
        {
            // The attachment content must be supplied as a stream.
            Contents = new MemoryStream(File.ReadAllBytes(filePath))
        };
        doc.EmbeddedFiles.Add(fileSpec);
    }
}
