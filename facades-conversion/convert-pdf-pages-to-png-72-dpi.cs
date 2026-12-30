// Convert PDF Pages to PNG with 72 DPI
//
// Shows how to load a PDF with PdfConverter, set a 72 DPI resolution, convert pages 1‑2 to PNG
// images and save them to disk.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.Drawing.Imaging;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // Resolution is defined here

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputDir = "PngPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable – wrap it in a using block.
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF.
            converter.BindPdf(inputPdf);

            // Set conversion range and resolution.
            converter.StartPage = 1;                     // first page to convert
            converter.EndPage   = 2;                     // last page to convert
            converter.Resolution = new Resolution(72);   // 72 DPI
            // Note: CoordinateType is not required for PdfConverter – CropBox is the default.

            // Prepare the conversion.
            converter.DoConvert();

            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.png");
                // Export the current page as PNG. The PNG format is loss‑less; the file size is reduced by the low DPI (72).
                converter.GetNextImage(outPath, ImageFormat.Png);
                Console.WriteLine($"Saved page {pageNumber} as PNG → {outPath}");
                pageNumber++;
            }

            // Release the PDF file.
            converter.Close();
        }
    }
}
