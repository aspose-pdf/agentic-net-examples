// Convert First Six PDF Pages to GIF Images
//
// Demonstrates loading a PDF with PdfConverter, setting a page range (1‑6), and converting each
// page to a GIF image using the standard conversion workflow.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf.Facades;
using Aspose.Pdf;
using Aspose.Pdf.Devices; // Added for Resolution

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "GifPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable, so use a using block for deterministic cleanup
        using (PdfConverter converter = new PdfConverter())
        {
            // Load the PDF document (can bind by path or by Document instance)
            converter.BindPdf(inputPdf);

            // Set the page range to convert (pages 1 through 6)
            converter.StartPage = 1;
            converter.EndPage   = 6;

            // Optional: set the resolution (DPI) for the rasterized images
            converter.Resolution = new Resolution(150);

            // Prepare the conversion – this replaces the removed StartConvert/EndConvert methods
            converter.DoConvert();

            int pageNumber = converter.StartPage;
            while (pageNumber <= converter.EndPage && converter.HasNextImage())
            {
                // Build the output file name for the current page
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.gif");

                // Save the next page directly as a GIF file. The overload requires the
                // target path and the desired ImageFormat.
                converter.GetNextImage(outputPath, ImageFormat.Gif);

                Console.WriteLine($"Saved page {pageNumber} as GIF: {outputPath}");
                pageNumber++;
            }
        }

        Console.WriteLine("Conversion completed.");
    }
}
