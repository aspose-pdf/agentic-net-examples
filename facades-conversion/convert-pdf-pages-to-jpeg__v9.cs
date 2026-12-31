// Convert PDF Pages 1-12 to JPEG Images
//
// Demonstrates loading a PDF with PdfConverter, setting a page range (1‑12), and converting each
// page to a JPEG image using default settings.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "OutputImages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the PDF document
                converter.BindPdf(inputPath);

                // Set the page range (1‑12)
                converter.StartPage = 1;
                converter.EndPage   = 12;

                // Optional: set resolution (default is 150 DPI)
                // converter.Resolution = new Resolution(150);

                // Prepare the conversion
                converter.DoConvert();

                // Export each page as a JPEG image
                int page = converter.StartPage;
                while (converter.HasNextImage())
                {
                    string outPath = Path.Combine(outputDir, $"page_{page}.jpg");
                    converter.GetNextImage(outPath, ImageFormat.Jpeg);
                    Console.WriteLine($"Saved page {page} as JPEG to '{outPath}'.");
                    page++;
                }

                // Release internal resources
                converter.Close();
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
