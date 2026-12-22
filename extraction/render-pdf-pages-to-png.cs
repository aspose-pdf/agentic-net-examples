// Render PDF Pages to PNG Images
//
// Loads a PDF document, iterates through each page, renders each page as a 300 DPI PNG bitmap (with
// optional transparent background), and saves the images to an output folder.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "PagesPng";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing (rule: page-indexing-one-based)
            for (int i = 1; i <= pdfDoc.Pages.Count; i++)
            {
                Page page = pdfDoc.Pages[i];

                // Use constructor to set DPI; Resolution property is read‑only
                var pngDevice = new PngDevice(new Resolution(300))
                {
                    TransparentBackground = true // optional: keep background transparent
                };

                string outputPath = Path.Combine(outputDir, $"Page_{i}.png");

                // Render the current page to the PNG file
                pngDevice.Process(page, outputPath);
            }
        }

        Console.WriteLine("All pages have been rendered to PNG files.");
    }
}
