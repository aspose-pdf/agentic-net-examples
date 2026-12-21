// Convert PDF to Multi‑Page TIFF
//
// Demonstrates loading a PDF document and converting the entire file into a single multi‑page TIFF
// image using Aspose.Pdf's TiffDevice with default settings.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.tiff";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document; using ensures deterministic disposal of the Document.
        using (Document pdfDoc = new Document(inputPath))
        {
            // TiffDevice does NOT implement IDisposable, so instantiate it without a using block.
            // The first constructor argument is a Resolution, not a string.
            TiffDevice tiffDevice = new TiffDevice(new Resolution(300));

            // Convert the entire PDF to a multi‑page TIFF using the default settings.
            // Process overload: Process(Document, fromPage, toPage, outputPath).
            tiffDevice.Process(pdfDoc, 1, pdfDoc.Pages.Count, outputPath);
        }

        Console.WriteLine($"PDF successfully converted to multi‑page TIFF: {outputPath}");
    }
}
