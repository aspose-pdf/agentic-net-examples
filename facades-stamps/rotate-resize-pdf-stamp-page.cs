// Rotate and Resize PDF Stamp on Specific Page
//
// Demonstrates loading a PDF, applying a stamp from another PDF, rotating it 60°, resizing it to
// 250 × 150 points, and placing the stamp on page 34.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string stampPdf = "stamp.pdf"; // PDF that contains the stamp page
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampPdf))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPdf}");
            return;
        }

        // Bind the target document that will receive the stamp
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);

            // Build the stamp definition
            var stamp = new Aspose.Pdf.Facades.Stamp();
            // Use the first page of the stamp PDF (change the page number if needed)
            stamp.BindPdf(stampPdf, 1);
            // Rotate the stamp 60 degrees
            stamp.Rotation = 60;
            // Set the desired size (width x height) in points
            stamp.SetImageSize(250, 150);
            // Apply the stamp only to page 34 (1‑based indexing)
            stamp.Pages = new[] { 34 };
            // Place the stamp in front of existing content (false = foreground)
            stamp.IsBackground = false;

            // Add the configured stamp to the document
            fileStamp.AddStamp(stamp);

            // Save the result
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
