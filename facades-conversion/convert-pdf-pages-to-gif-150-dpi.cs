// Convert PDF Pages 1-3 to GIF Images with 150 DPI
//
// Demonstrates using Aspose.Pdf.Facades.PdfConverter to load a PDF, set a 150 DPI resolution, and
// convert the first three pages to GIF images.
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
        const string outputDir = "GifPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable
        using (PdfConverter converter = new PdfConverter())
        {
            // Load and bind the PDF document
            converter.BindPdf(inputPdf);

            // Define the page range to convert (pages 1‑3)
            converter.StartPage = 1;
            converter.EndPage   = 3;

            // Set conversion resolution to 150 DPI (Resolution object, not int)
            converter.Resolution = new Resolution(150);

            // Prepare the conversion
            converter.DoConvert();

            // Convert each page to a GIF image – format is inferred from the file extension
            for (int page = 1; page <= 3; page++)
            {
                string outPath = Path.Combine(outputDir, $"Page_{page}.gif");
                converter.GetNextImage(outPath);
                Console.WriteLine($"Saved page {page} as GIF: {outPath}");
            }
        }
    }
}
