// Convert PDF Pages 2-4 to PNG Images
//
// Demonstrates loading a PDF with PdfConverter, selecting a page range (pages 2 to 4), and
// converting each selected page to a PNG image file.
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
        const string outputDir = "Pages_2_to_4";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable; ensure deterministic disposal.
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF file.
            converter.BindPdf(inputPdf);

            // Define the page range to convert.
            converter.StartPage = 2;
            converter.EndPage   = 4;

            // Set desired resolution (dots per inch).
            converter.Resolution = new Resolution(150);

            // Prepare the conversion.
            converter.DoConvert();

            // Export each selected page as a PNG image.
            int page = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"Page_{page}.png");
                converter.GetNextImage(outPath, ImageFormat.Png);
                Console.WriteLine($"Saved page {page} as PNG to '{outPath}'.");
                page++;
            }
        }
    }
}
