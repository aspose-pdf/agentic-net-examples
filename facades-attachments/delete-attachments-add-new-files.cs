// Refresh PDF Attachments by Deleting and Adding Files
//
// Demonstrates how to remove all existing attachments from a PDF using PdfContentEditor, then add
// new file attachments with the high‑level Document API, and save the result.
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
        const string attachmentPath1 = "file1.txt";
        const string attachmentPath2 = "file2.jpg";

        // Verify that the source PDF and attachment files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(attachmentPath1))
        {
            Console.Error.WriteLine($"Attachment not found: {attachmentPath1}");
            return;
        }
        if (!File.Exists(attachmentPath2))
        {
            Console.Error.WriteLine($"Attachment not found: {attachmentPath2}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Delete all existing attachments using PdfContentEditor
        // ------------------------------------------------------------
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPdf);
        editor.DeleteAttachments();
        // Save the intermediate result (attachments removed)
        editor.Save(outputPdf);
        editor.Close();

        // ------------------------------------------------------------
        // 2. Add the two new attachments using the high‑level API
        // ------------------------------------------------------------
        var pdfDoc = new Document(outputPdf);

        var fileSpec1 = new FileSpecification(Path.GetFileName(attachmentPath1), "First attachment")
        {
            Contents = new MemoryStream(File.ReadAllBytes(attachmentPath1))
        };
        pdfDoc.EmbeddedFiles.Add(fileSpec1);

        var fileSpec2 = new FileSpecification(Path.GetFileName(attachmentPath2), "Second attachment")
        {
            Contents = new MemoryStream(File.ReadAllBytes(attachmentPath2))
        };
        pdfDoc.EmbeddedFiles.Add(fileSpec2);

        // Save the final PDF with the new attachments
        pdfDoc.Save(outputPdf);

        Console.WriteLine($"All attachments refreshed and saved to '{outputPdf}'.");
    }
}
