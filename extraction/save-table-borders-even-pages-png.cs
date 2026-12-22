// Save Table Borders from Even PDF Pages as PNG
//
// The example opens a PDF, iterates over even‑numbered pages, and renders each page to a PNG file
// using Aspose.Pdf. It demonstrates how to export page graphics (e.g., table borders) as
// high‑resolution images.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices; // for PngDevice and Resolution

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";          // source PDF
        const string outputDir = "TableBorders";       // folder for PNG files

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Wrap the Document in a using block (lifecycle rule)
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf (global rule)
            for (int pageNum = 2; pageNum <= doc.Pages.Count; pageNum += 2) // even‑numbered pages only
            {
                // Prepare PNG output path for this page
                string pngPath = Path.Combine(outputDir, $"Page_{pageNum}_Tables.png");

                // Create a PNG device with the desired resolution
                Resolution resolution = new Resolution(300);
                using (FileStream imageStream = new FileStream(pngPath, FileMode.Create))
                {
                    PngDevice pngDevice = new PngDevice(resolution);
                    // Render only the current page to PNG. Pages collection is 1‑based.
                    pngDevice.Process(doc.Pages[pageNum], imageStream);
                }

                Console.WriteLine($"Saved table borders from page {pageNum} to '{pngPath}'.");
            }
        }
    }
}
