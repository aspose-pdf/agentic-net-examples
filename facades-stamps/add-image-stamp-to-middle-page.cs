// Add Image Stamp to Middle Page of PDF
//
// Shows how to load a PDF, determine its middle page, apply a 180° rotated image stamp to that page
// using PdfFileStamp, and save the modified document.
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
        const string inputPath = "flyer.pdf";
        const string outputPath = "flyer_mid.pdf";
        const string stampImagePath = "stamp.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // Get total page count using PdfFileInfo (PdfFileStamp has no GetPageCount)
        var fileInfo = new PdfFileInfo(inputPath);
        int pageCount = fileInfo.NumberOfPages;
        fileInfo.Close();

        // Compute the middle page (1‑based indexing)
        int middlePage = (pageCount / 2) + 1;

        // Create a Facades Stamp for the image (ImageStamp does not support Rotation)
        var imageStamp = new Aspose.Pdf.Facades.Stamp();
        imageStamp.BindImage(stampImagePath);
        imageStamp.Rotation = 180;               // rotate 180 degrees
        imageStamp.Pages = new[] { middlePage }; // apply only to the middle page
        // Optional: set origin or size if needed, e.g.:
        // imageStamp.SetOrigin(100f, 200f);
        // imageStamp.SetImageSize(150f, 100f);

        // Apply the stamp using PdfFileStamp
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);
            pdfStamp.AddStamp(imageStamp);
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Image stamp added to page {middlePage} and saved as '{outputPath}'.");
    }
}
