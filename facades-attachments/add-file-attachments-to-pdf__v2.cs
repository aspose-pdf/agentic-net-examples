// Add File Attachments to PDF from Streams
//
// Shows how to load a PDF, create FileSpecification objects from file streams with distinct
// descriptions, embed them as attachments, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string attachPath1 = "attachment1.pdf";
        const string attachPath2 = "attachment2.docx";

        // Verify that all required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(attachPath1))
        {
            Console.Error.WriteLine($"First attachment not found: {attachPath1}");
            return;
        }
        if (!File.Exists(attachPath2))
        {
            Console.Error.WriteLine($"Second attachment not found: {attachPath2}");
            return;
        }

        // Load the PDF document (high‑level API)
        Document pdf = new Document(inputPdfPath);

        // Add first attachment from a stream with a distinct description
        using (FileStream stream1 = File.OpenRead(attachPath1))
        {
            var fileSpec1 = new FileSpecification(
                Path.GetFileName(attachPath1),               // displayed file name
                "First attachment: PDF document")          // description
            {
                Contents = new MemoryStream()
            };
            stream1.CopyTo(fileSpec1.Contents);
            pdf.EmbeddedFiles.Add(fileSpec1);
        }

        // Add second attachment from a stream with a distinct description
        using (FileStream stream2 = File.OpenRead(attachPath2))
        {
            var fileSpec2 = new FileSpecification(
                Path.GetFileName(attachPath2),
                "Second attachment: Word document")
            {
                Contents = new MemoryStream()
            };
            stream2.CopyTo(fileSpec2.Contents);
            pdf.EmbeddedFiles.Add(fileSpec2);
        }

        // Save the modified PDF with the new attachments
        pdf.Save(outputPdfPath);

        Console.WriteLine($"PDF saved with attachments to '{outputPdfPath}'.");
    }
}
