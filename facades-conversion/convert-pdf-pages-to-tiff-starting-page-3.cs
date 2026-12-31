// Convert PDF Pages Starting from Page 3 to TIFF Images
//
// Demonstrates loading a PDF with PdfConverter, setting the start page to 3, and converting each
// subsequent page to separate TIFF files using the default resolution.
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
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF document
            converter.BindPdf(inputPdf);

            // Convert from page 3 to the last page
            converter.StartPage = 3;
            converter.EndPage   = converter.PageCount; // PageCount is read‑only after BindPdf

            // Default resolution (72 dpi) is used when Resolution is not set.
            // If you need to specify it explicitly you can uncomment the next line:
            // converter.Resolution = new Resolution(72);

            // Prepare the conversion
            converter.DoConvert();

            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"page_{pageNumber}.tiff");
                // Save the current page as a TIFF image
                converter.GetNextImage(outPath, ImageFormat.Tiff);
                Console.WriteLine($"Saved page {pageNumber} as TIFF → {outPath}");
                pageNumber++;
            }

            converter.Close();
        }

        Console.WriteLine("Conversion completed.");
    }
}
