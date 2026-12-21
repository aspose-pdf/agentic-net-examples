// Convert Even PDF Pages to JPEG Images
//
// Loads a PDF document, iterates over its even‑numbered pages, and saves each page as a 300 DPI
// JPEG file using Aspose.Pdf's JpegDevice.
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
        const string outputDir = "EvenPagesJpeg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // JpegDevice with 300 DPI (devices are not IDisposable, so no using block)
                JpegDevice jpegDevice = new JpegDevice(300);

                // Aspose.Pdf uses 1‑based page indexing
                for (int i = 2; i <= pdfDoc.Pages.Count; i += 2) // iterate over even pages
                {
                    Page page = pdfDoc.Pages[i];
                    string outPath = Path.Combine(outputDir, $"page_{i}.jpg");

                    jpegDevice.Process(page, outPath);

                    Console.WriteLine($"Saved even page {i} as JPEG to '{outPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
