// Extract Images from Page 8 as PNG
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfExtractor to extract all images used on page 8 of a
// PDF and save them as PNG files.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputDir = "ExtractedImages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Extract images from page 8 using the default extraction mode (all used images are extracted)
        using (PdfExtractor extractor = new PdfExtractor())
        {
            extractor.BindPdf(pdfPath);
            // set the page range – page numbers are 1‑based
            extractor.StartPage = 8;
            extractor.EndPage   = 8;

            // Enable image extraction. The ExtractImageMode enum/property is not available in the
            // referenced Aspose.Pdf.Facades version, so we rely on the default behavior.
            extractor.ExtractImage();

            int imgCount = 1;
            while (extractor.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"Page8_Image{imgCount}.png");
                // GetNextImage writes the image directly to a file; specify PNG format
                extractor.GetNextImage(outPath, ImageFormat.Png);
                imgCount++;
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}
