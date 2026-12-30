// Convert PDF Pages to PNG Images
//
// Loads a PDF document with Aspose.Pdf, creates a PNG device, and converts each page to a PNG file
// using the default 300 DPI resolution.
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
        const string outputDir = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document (Document implements IDisposable, so using is fine)
        using var pdfDocument = new Document(inputPdf);

        // Create a PNG device – devices are concrete but NOT IDisposable, so no using block.
        // The constructor can be used to set the resolution (default 300 DPI).
        var pngDevice = new PngDevice(new Resolution(300));

        // Convert each page to PNG using the device
        for (int pageNumber = 1; pageNumber <= pdfDocument.Pages.Count; pageNumber++)
        {
            string outputPath = Path.Combine(outputDir, $"Page_{pageNumber}.png");
            pngDevice.Process(pdfDocument.Pages[pageNumber], outputPath);
            Console.WriteLine($"Saved page {pageNumber} to {outputPath}");
        }
    }
}
