// Apply Background Stamp with Rotation to Specific PDF Page
//
// Demonstrates loading a PDF, creating a background stamp from page 8, rotating it 270°, applying
// it to page 8 of the same document, and saving the stamped PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the target PDF (the document that will receive the stamp)
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);

            // Create a Stamp object that represents the content to be stamped.
            // Here we use page 8 of the same PDF as the stamp source.
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindPdf(inputPath, 8);          // source PDF + source page number
            stamp.IsBackground = true;            // place stamp behind existing content
            stamp.Rotation = 270;                  // rotate stamp 270° clockwise
            stamp.Pages = new[] { 8 };             // apply stamp to page 8 of the target PDF
            // Optional: set origin if you need a specific position
            // stamp.SetOrigin(0, 0);

            // Apply the configured stamp
            fileStamp.AddStamp(stamp);

            // Save the result
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
