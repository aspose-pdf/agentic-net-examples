// Add Footer Image Stamp to PDF Using PdfFileStamp
//
// Demonstrates binding a PDF, creating an image stamp from a TIF file via FileStream, positioning
// it 30 points from the bottom of each page, and saving the stamped PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string stampImage = "stamp.tif";
        const string outputPdf  = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        // Bind the source PDF
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);

            // Create a Facade Stamp that uses the image stream
            var stamp = new Aspose.Pdf.Facades.Stamp();
            using (FileStream imgStream = File.OpenRead(stampImage))
            {
                stamp.BindImage(imgStream); // image becomes the stamp content
            }

            // Position the stamp at the bottom of each page (left‑aligned, 30 pt margin)
            stamp.SetOrigin(0, 30); // X = 0 (left), Y = 30 points from bottom

            // Apply the stamp to all pages (default). No need to set Pages array.
            fileStamp.AddStamp(stamp);

            // Save the stamped PDF
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
