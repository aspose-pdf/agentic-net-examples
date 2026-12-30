// Convert PDF Pages 1-5 to GIF using PdfConverter
//
// Demonstrates loading a PDF with PdfConverter, setting the CropBox coordinate type and 72 DPI
// resolution, then converting pages 1‑5 to GIF images.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "GifPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable – wrap it in a using block.
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF file.
            converter.BindPdf(inputPdf);

            // Use the CropBox as the coordinate reference.
            converter.CoordinateType = PageCoordinateType.CropBox;

            // Set the desired resolution (72 DPI).
            converter.Resolution = new Resolution(72);

            // Convert pages 1 through 5.
            for (int pageNumber = 1; pageNumber <= 5; pageNumber++)
            {
                // Ensure the requested page exists.
                if (pageNumber > converter.PageCount)
                {
                    Console.WriteLine($"Page {pageNumber} does not exist. Stopping conversion.");
                    break;
                }

                // Convert the current page to a temporary TIFF file.
                converter.StartPage = pageNumber;
                converter.EndPage   = pageNumber;
                converter.DoConvert();

                string tiffPath = Path.Combine(outputDir, $"page_{pageNumber}.tiff");
                converter.SaveAsTIFF(tiffPath);

                // Load the TIFF and save it as GIF.
                using (System.Drawing.Image img = System.Drawing.Image.FromFile(tiffPath))
                {
                    string gifPath = Path.Combine(outputDir, $"page_{pageNumber}.gif");
                    img.Save(gifPath, ImageFormat.Gif);
                    Console.WriteLine($"Saved page {pageNumber} as GIF to '{gifPath}'.");
                }

                // Clean up the temporary TIFF.
                File.Delete(tiffPath);
            }
        }
    }
}
