// Convert PDF to Multi‑Page TIFF with 300 DPI
//
// Demonstrates how to convert a PDF document into a single multi‑page TIFF image using Aspose.Pdf's
// TiffDevice with a custom 300 DPI resolution.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTiff = "output.tif";
        const int resolutionDpi = 300;

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF document.
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Create a TiffDevice with the desired resolution.
            var resolution = new Resolution(resolutionDpi);
            // Optional: configure TiffSettings (compression, depth, etc.).
            var tiffSettings = new TiffSettings
            {
                Compression = CompressionType.LZW // you can choose other CompressionType values
            };
            var tiffDevice = new TiffDevice(resolution, tiffSettings);

            // Render all pages to a single multi‑page TIFF.
            tiffDevice.Process(pdfDoc, outputTiff);
        }

        Console.WriteLine($"PDF successfully converted to multi‑page TIFF: {outputTiff}");
    }
}
