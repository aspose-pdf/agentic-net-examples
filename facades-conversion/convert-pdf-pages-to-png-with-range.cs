// Convert PDF Pages to PNG Images with PdfConverter
//
// Demonstrates loading a PDF with PdfConverter, setting a page range and resolution, and converting
// each selected page to a PNG image.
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
        const string inputPdf = "input.pdf";
        const string outputDir = "output_images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // PdfConverter is cross‑platform and implements IDisposable
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the source PDF file
                converter.BindPdf(inputPdf);

                // Set the page range and resolution (Resolution object, not an int)
                converter.StartPage = 3;
                converter.EndPage   = 9;
                converter.Resolution = new Resolution(300);

                // Prepare the conversion
                converter.DoConvert();

                // Convert each page to a PNG image. GetNextImage infers the format from the file extension.
                for (int page = converter.StartPage; page <= converter.EndPage; page++)
                {
                    string outPath = Path.Combine(outputDir, $"page_{page}.png");
                    converter.GetNextImage(outPath);
                    Console.WriteLine($"Saved page {page} → {outPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
