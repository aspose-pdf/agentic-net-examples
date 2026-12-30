// Convert PDF Pages 5‑7 to TIFF Images
//
// Shows how to bind a PDF with PdfConverter, set a specific page range (pages 5 to 7), and export
// each page as an individual TIFF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "TiffPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the PDF document
                converter.BindPdf(inputPdf);

                // Define the page range to convert (pages 5‑7 inclusive)
                converter.StartPage = 5;
                converter.EndPage   = 7;

                // Optional: set the resolution (dpi) for the rasterized images
                converter.Resolution = new Resolution(150);

                // Prepare the conversion – no arguments are required
                converter.DoConvert();

                // Export each page in the range as a separate TIFF file
                int pageNumber = converter.StartPage;
                while (converter.HasNextImage())
                {
                    string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.tiff");
                    converter.GetNextImage(outPath, ImageFormat.Tiff);
                    Console.WriteLine($"Saved page {pageNumber} as TIFF → {outPath}");
                    pageNumber++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
