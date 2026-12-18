// Add Multiple File Attachments to a PDF
//
// Demonstrates how to load an existing PDF with Aspose.Pdf, embed two different files as
// attachments with distinct descriptions, and save the resulting PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string attachmentPath1 = "attachment1.txt";
        const string attachmentPath2 = "attachment2.pdf";
        const string outputPdfPath = "output_with_attachments.pdf";

        // Verify that all required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // First attachment with a distinct description
            var attach1 = new FileSpecification(Path.GetFileName(attachmentPath1));
            attach1.Contents = new MemoryStream(File.ReadAllBytes(attachmentPath1));
            attach1.Description = "First attachment: sample text file";
            doc.EmbeddedFiles.Add(attach1);

            // Second attachment with its own description
            var attach2 = new FileSpecification(Path.GetFileName(attachmentPath2));
            attach2.Contents = new MemoryStream(File.ReadAllBytes(attachmentPath2));
            attach2.Description = "Second attachment: sample PDF document";
            doc.EmbeddedFiles.Add(attach2);

            // Save the modified PDF; Document.Save writes a PDF regardless of extension
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with attachments to '{outputPdfPath}'.");
    }
}
