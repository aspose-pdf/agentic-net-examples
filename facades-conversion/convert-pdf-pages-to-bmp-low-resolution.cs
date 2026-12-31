// Convert PDF Pages to BMP Images with Low Resolution
//
// Demonstrates how to load a PDF with PdfConverter, set a 72 DPI resolution, and rasterize each
// page to a BMP image file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "BmpPages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable – wrap it in a using block.
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF file.
            converter.BindPdf(inputPdfPath);

            // Set a low resolution (72 DPI) for the rasterization.
            converter.Resolution = new Resolution(72);

            // Perform the conversion preparation.
            converter.DoConvert();

            int pageNumber = 1;
            // Retrieve each page as an image until no more pages are available.
            while (converter.HasNextImage())
            {
                string outputPath = Path.Combine(outputFolder, $"page_{pageNumber}.bmp");
                // Save the rasterized page directly as BMP.
                converter.GetNextImage(outputPath);
                Console.WriteLine($"Saved BMP: {outputPath}");
                pageNumber++;
            }
        }

        Console.WriteLine("All pages have been converted to BMP images.");
    }
}
