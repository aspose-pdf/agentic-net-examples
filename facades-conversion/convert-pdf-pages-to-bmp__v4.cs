// Convert PDF Pages to BMP Images
//
// Demonstrates loading a PDF with Aspose.Pdf, applying standard conversion options, and converting
// each page into separate BMP image files.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "PagesBmp";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document
        Document pdfDocument = new Document(inputPdf);

        // Standard conversion options – 150 DPI resolution (you can adjust as needed)
        Resolution resolution = new Resolution(150);
        BmpDevice bmpDevice = new BmpDevice(resolution);

        // Convert each page to a separate BMP image
        for (int pageNumber = 1; pageNumber <= pdfDocument.Pages.Count; pageNumber++)
        {
            string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.bmp");
            // The Process method writes the bitmap for the specified page
            bmpDevice.Process(pdfDocument.Pages[pageNumber], outPath);
        }

        Console.WriteLine("All pages have been converted to BMP images.");
    }
}
