// Save Odd-Numbered PDF Pages as PNG
//
// Loads a PDF document, iterates over odd‑numbered pages, and renders each page to a PNG image
// using Aspose.Pdf.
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
        const string inputPath = "input.pdf";
        const string outputDir = "TableBorders";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Define the resolution for the PNG output (300 DPI gives clear graphics)
            Resolution resolution = new Resolution(300);
            PngDevice pngDevice = new PngDevice(resolution);

            // Iterate over odd‑numbered pages (Aspose.Pdf uses 1‑based indexing)
            for (int pageNumber = 1; pageNumber <= doc.Pages.Count; pageNumber += 2)
            {
                string pngPath = Path.Combine(outputDir, $"Page_{pageNumber}.png");

                // Render the specific page to a PNG file
                using (FileStream imageStream = new FileStream(pngPath, FileMode.Create))
                {
                    pngDevice.Process(doc.Pages[pageNumber], imageStream);
                }

                Console.WriteLine($"Saved table borders (page {pageNumber}) to: {pngPath}");
            }
        }
    }
}
