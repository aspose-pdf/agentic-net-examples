// Add Stamp to PDF Page at Specific Coordinates
//
// Demonstrates how to load a PDF, create a stamp from a specific page, set its origin to (10,10) on
// page 31, and save the stamped document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.Drawing;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stamped_output.pdf";

        if (!System.IO.File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the target PDF
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);

            // Create a stamp based on page 31 of the same PDF (or any other source PDF)
            Stamp stamp = new Stamp();
            stamp.BindPdf(inputPath, 31);          // source page for the stamp
            stamp.Pages = new[] { 31 };            // apply to page 31 of the target PDF
            stamp.SetOrigin(10, 10);               // position on the page
            stamp.IsBackground = false;            // place in front of existing content

            // Add the configured stamp to the document
            fileStamp.AddStamp(stamp);

            // Save the stamped PDF
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
