// Add Multiple File Attachments to a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, attaching two files using FileSpecification, and
// saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths for the source PDF, output PDF and the two files to attach
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string attachPath1   = "file1.txt";
        const string attachPath2   = "image.png";

        // Verify that all required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(attachPath1))
        {
            Console.Error.WriteLine($"Attachment 1 not found: {attachPath1}");
            return;
        }
        if (!File.Exists(attachPath2))
        {
            Console.Error.WriteLine($"Attachment 2 not found: {attachPath2}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // First attachment
            var attachment1 = new FileSpecification(attachPath1)
            {
                Description = "First attached file"
            };
            pdfDoc.EmbeddedFiles.Add(attachment1);

            // Second attachment
            var attachment2 = new FileSpecification(attachPath2)
            {
                Description = "Second attached file"
            };
            pdfDoc.EmbeddedFiles.Add(attachment2);

            // Save the updated PDF (still within the using block)
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with attachments to '{outputPdfPath}'.");
    }
}
