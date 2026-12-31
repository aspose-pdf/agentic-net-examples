// Convert PDF Pages to PNG Images with PdfConverter
//
// Demonstrates loading a PDF with Aspose.Pdf.Facades.PdfConverter, converting each page to an
// image, and saving the pages as PNG files.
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
        const string outputDir = "Pages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // PdfConverter implements IDisposable; ensure deterministic disposal
            using (PdfConverter converter = new PdfConverter())
            {
                // Load and bind the PDF document
                converter.BindPdf(inputPdf);

                // Optional: limit pages and set resolution (adjust as needed)
                converter.StartPage = 1;
                // converter.EndPage = converter.GetPageCount(); // uncomment if you need to set an explicit end page
                converter.Resolution = new Resolution(150); // Aspose.Pdf.Devices.Resolution

                // Prepare the converter for image extraction
                converter.DoConvert();

                int pageNumber = 1;
                // Iterate over each generated image and save directly to PNG files
                while (converter.HasNextImage())
                {
                    string outputPath = Path.Combine(outputDir, $"Page_{pageNumber}.png");
                    // GetNextImage(string path) saves the current page image to the specified file
                    converter.GetNextImage(outputPath);
                    pageNumber++;
                }
            }

            Console.WriteLine("PDF pages have been converted to PNG images.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
