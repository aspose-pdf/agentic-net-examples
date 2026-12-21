// Convert Specific PDF Pages to PNG Images
//
// Loads a PDF file, extracts pages 3, 6, and 9, and saves each page as a PNG image with a width of
// 100 pixels while preserving the aspect ratio.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages to export as PNG
            int[] targetPages = { 3, 6, 9 };

            foreach (int pageNumber in targetPages)
            {
                // Verify the page exists (Aspose.Pdf uses 1‑based indexing)
                if (pageNumber > doc.Pages.Count)
                {
                    Console.WriteLine($"Page {pageNumber} does not exist, skipping.");
                    continue;
                }

                // Configure PNG device: use constructor overload to set width (height = 0 preserves aspect ratio)
                PngDevice pngDevice = new PngDevice(100, 0);

                string outputPath = $"page_{pageNumber}.png";

                // Render the page to PNG and write to file
                using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    pngDevice.Process(doc.Pages[pageNumber], outStream);
                }

                Console.WriteLine($"Saved page {pageNumber} as {outputPath}");
            }
        }
    }
}
