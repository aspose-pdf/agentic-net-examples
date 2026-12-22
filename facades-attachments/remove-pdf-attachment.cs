// Remove PDF Attachment Using Aspose.Pdf
//
// Shows how to load a PDF, check for embedded files, delete the first attachment, and save the
// cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the PDF with the high‑level Document API. Attachments are accessed via the EmbeddedFiles collection.
        Document pdf = new Document(sourcePath);

        // Remove the first attachment if any exist.
        if (pdf.EmbeddedFiles != null && pdf.EmbeddedFiles.Count > 0)
        {
            // The EmbeddedFiles collection is 1‑based for indexing.
            string attachmentName = pdf.EmbeddedFiles[1].Name;
            // Delete expects the attachment name (string), not an index.
            pdf.EmbeddedFiles.Delete(attachmentName);
            Console.WriteLine($"Deleted attachment: {attachmentName}");
        }
        else
        {
            Console.WriteLine("No attachments found to delete.");
        }

        // Save the cleaned PDF.
        pdf.Save(outputPath);
        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
