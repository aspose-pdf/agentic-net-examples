// Convert PDF Pages 1-8 to BMP Images
//
// Demonstrates how to load a PDF with PdfConverter, set a page range and resolution, and convert
// the first eight pages to BMP image files.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "BmpPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable, so wrap it in a using block
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF document
            converter.BindPdf(inputPdf);

            // Set the page range to convert (pages 1 through 8)
            converter.StartPage = 1;
            converter.EndPage   = 8;

            // Set the rendering resolution (250 DPI) – Resolution is a struct, not an int
            converter.Resolution = new Resolution(250);

            // Prepare the conversion
            converter.DoConvert();

            // Convert each page in the range to a BMP image
            for (int pageNumber = converter.StartPage; pageNumber <= converter.EndPage; pageNumber++)
            {
                string outputPath = Path.Combine(outputDir, $"Page_{pageNumber}.bmp");
                // GetNextImage saves the next page using the file extension to determine format
                converter.GetNextImage(outputPath);
                Console.WriteLine($"Saved page {pageNumber} as BMP to '{outputPath}'.");
            }
        }

        Console.WriteLine("Conversion completed.");
    }
}
