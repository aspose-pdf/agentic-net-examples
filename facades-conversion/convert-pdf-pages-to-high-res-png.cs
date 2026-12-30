// Convert PDF Pages to High-Resolution PNG Images
//
// Demonstrates loading a PDF with PdfConverter, setting a page range and 300 DPI resolution, and
// converting pages 2‑4 to PNG files.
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
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "Images";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable, so wrap it in a using block
        using (PdfConverter converter = new PdfConverter())
        {
            // Load the PDF document
            converter.BindPdf(inputPdfPath);

            // Set the page range to convert (pages 2 through 4)
            converter.StartPage = 2;
            converter.EndPage   = 4;

            // Set high resolution (300 DPI) for image conversion
            converter.Resolution = new Resolution(300);

            // Perform the conversion preparation
            converter.DoConvert();

            // Save each page in the range as a PNG image. The file extension determines the format.
            for (int pageNumber = converter.StartPage; pageNumber <= converter.EndPage; pageNumber++)
            {
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.png");
                // GetNextImage writes the current page to the specified file; format is inferred from extension.
                converter.GetNextImage(outputPath);
                Console.WriteLine($"Page {pageNumber} saved as {outputPath}");
            }
        }

        Console.WriteLine("Conversion completed.");
    }
}
