// Insert Multiple Images into PDF using PdfFileMend
//
// Shows how to bind an existing PDF, add several images to specific pages with coordinates, and
// save the modified document using Aspose.Pdf.Facades.PdfFileMend.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "imageRich.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePath}");
            return;
        }

        // PdfFileMend does not implement IDisposable, so we instantiate it directly.
        var mend = new PdfFileMend();
        mend.BindPdf(sourcePath);

        // Add images to specific pages. The AddImage method expects the page number and the
        // lower‑left (llx, lly) and upper‑right (urx, ury) coordinates of the rectangle where
        // the image will be placed. Here we calculate the upper‑right coordinates from the
        // desired width and height.
        try
        {
            // image1: width = 200, height = 150
            mend.AddImage("image1.jpg", 1, 100f, 500f, 100f + 200f, 500f + 150f);

            // image2: width = 300, height = 200
            mend.AddImage("image2.png", 2, 50f, 400f, 50f + 300f, 400f + 200f);

            // image3: width = 250, height = 250
            mend.AddImage("image3.tif", 3, 150f, 250f, 150f + 250f, 250f + 250f);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error inserting images: {ex.Message}");
            return;
        }

        // Save the modified PDF and release resources.
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"Images inserted and saved to '{outputPath}'.");
    }
}
