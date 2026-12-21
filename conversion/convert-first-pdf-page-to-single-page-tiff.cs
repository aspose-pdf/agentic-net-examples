// Convert First PDF Page to TIFF Image
//
// Shows how to load a PDF with Aspose.Pdf, verify it contains pages, and use TiffDevice to render
// the first page as a single‑page TIFF file.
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
        const string outputTiff = "output.tiff";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdf))
            {
                // Verify that the PDF has at least one page
                if (pdfDoc.Pages.Count < 1)
                {
                    Console.Error.WriteLine("The PDF contains no pages.");
                    return;
                }

                // Create a TiffDevice – the first argument is a Resolution, not a file name
                var resolution = new Resolution(300); // 300 DPI, adjust as needed
                var tiffDevice = new TiffDevice(resolution);

                // Convert only the first page to a single‑page TIFF file
                tiffDevice.Process(pdfDoc, 1, 1, outputTiff);
            }

            Console.WriteLine($"First page saved as TIFF: {outputTiff}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
