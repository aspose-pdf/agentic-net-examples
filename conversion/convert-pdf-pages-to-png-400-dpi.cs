// Export PDF Pages to PNG Images at 400 DPI
//
// Shows how to load a PDF with Aspose.Pdf, iterate through its pages, and render each page as a
// 400‑DPI PNG file saved to a specified folder.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices; // PngDevice and Resolution reside here

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "PagesPng";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate using 1‑based page indexing (Aspose.Pdf uses 1‑based indexes)
            for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
            {
                // Prepare PNG output path for the current page
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.png");

                // Configure PNG device with 400 DPI resolution
                var resolution = new Resolution(400);
                var pngDevice = new PngDevice(resolution);

                // Render the specific page to PNG file
                pngDevice.Process(pdfDoc.Pages[pageNumber], outputPath);

                Console.WriteLine($"Saved page {pageNumber} as PNG to '{outputPath}'.");
            }
        }

        Console.WriteLine("All pages have been exported.");
    }
}
