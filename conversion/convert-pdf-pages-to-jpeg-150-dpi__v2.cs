// Convert PDF Pages to JPEG Images
//
// Demonstrates how to convert each page of a PDF document into separate JPEG files using
// Aspose.Pdf's JpegDevice with a 150 DPI resolution.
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
        const string outputDir = "OutputImages";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Load PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Create a JPEG device with 150 DPI resolution (devices are not IDisposable)
            JpegDevice jpegDevice = new JpegDevice(new Resolution(150));

            // Pages are 1‑based in Aspose.Pdf
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                string outputPath = Path.Combine(outputDir, $"page_{pageNum}.jpg");
                // Convert the specific page to JPEG
                jpegDevice.Process(pdfDoc.Pages[pageNum], outputPath);
            }
        }

        Console.WriteLine("PDF successfully converted to JPEG images.");
    }
}
