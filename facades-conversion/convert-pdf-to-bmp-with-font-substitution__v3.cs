// Convert PDF Pages to BMP Images with Font Substitution
//
// Loads a PDF, registers a font substitution, sets a rasterization resolution, and converts each
// page to a separate BMP image using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // SimpleFontSubstitution
using Aspose.Pdf.Devices; // Resolution, BmpDevice

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "BmpPages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document to obtain page count.
        Document pdfDoc = new Document(inputPath);

        // Add a font substitution before any rendering takes place.
        FontRepository.Substitutions.Add(
            new SimpleFontSubstitution("Times New Roman", "Arial"));

        // Define the resolution for rasterization.
        Resolution resolution = new Resolution(300);
        // Devices (BmpDevice, JpegDevice, etc.) are not IDisposable – instantiate directly.
        BmpDevice bmpDevice = new BmpDevice(resolution);

        // Convert each page to a separate BMP image.
        for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
        {
            string bmpPath = Path.Combine(outputDir, $"page_{pageNumber}.bmp");
            // BmpDevice renders a single page to BMP.
            bmpDevice.Process(pdfDoc.Pages[pageNumber], bmpPath);
        }

        Console.WriteLine($"PDF pages have been converted to BMP images in '{outputDir}'.");
    }
}
