// Shrink Image Stamp on Specific PDF Page
//
// Shows how to load a PDF with PdfFileStamp, add an image stamp that is resized smaller than the
// original, apply it only to page 11, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string stampImagePath = "stamp.png";

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // PdfFileStamp implements IDisposable, so wrap it in a using block
        using (PdfFileStamp stamper = new PdfFileStamp())
        {
            // Load the source PDF
            stamper.BindPdf(inputPdfPath);

            // Position (x, y) where the stamp will be placed on page 11 (points from left/bottom)
            float x = 100f; // points from the left
            float y = 100f; // points from the bottom

            // Desired size for the stamp (smaller than the original image)
            float width = 50f;  // points
            float height = 50f; // points

            // Create and configure the stamp
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(stampImagePath);      // load the image to be stamped (replaces SetImage)
            stamp.SetOrigin(x, y);               // set lower‑left corner
            stamp.SetImageSize(width, height);   // shrink the image
            stamp.Pages = new int[] { 11 };      // apply only to page 11
            stamp.IsBackground = false;          // place on top of existing content (optional)

            // Add the configured stamp to the PDF
            stamper.AddStamp(stamp);

            // Save the modified PDF
            stamper.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
