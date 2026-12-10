// Add Rotated Image Stamp to Specific PDF Pages
//
// Demonstrates loading a PDF, applying an image stamp with a 120° rotation to pages 5‑7, and saving
// the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfFileStamp and Stamp are defined here

class Program
{
    static void Main()
    {
        const string inputPath = "catalog.pdf";
        const string outputPath = "catalog_rot120.pdf";
        const string stampImage = "stamp.png"; // path to the image to be used as stamp

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        try
        {
            // Create a Facades Stamp, bind the image, set rotation and target pages
            Stamp imgStamp = new Stamp();
            imgStamp.BindImage(stampImage);
            imgStamp.Rotation = 120;               // rotation in degrees (clockwise)
            imgStamp.IsBackground = false;        // place stamp on top of page content
            imgStamp.Pages = new[] { 5, 6, 7 };     // pages that will receive the stamp

            // PdfFileStamp implements IDisposable – wrap it in a using block
            using (PdfFileStamp pdfStamp = new PdfFileStamp())
            {
                // Bind the source PDF
                pdfStamp.BindPdf(inputPath);

                // Apply the configured stamp (single‑argument overload)
                pdfStamp.AddStamp(imgStamp);

                // Save the modified PDF
                pdfStamp.Save(outputPath);
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
