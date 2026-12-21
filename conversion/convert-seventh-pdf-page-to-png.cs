// Convert Seventh PDF Page to PNG with Verdana Font at 300 DPI
//
// Loads a PDF, verifies it has at least seven pages, and renders the seventh page to a PNG image
// using a 300 DPI resolution and Verdana as the fallback font.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "page7.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least seven pages (1‑based indexing)
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The PDF contains fewer than 7 pages.");
                return;
            }

            // Retrieve the seventh page (Aspose.Pdf uses 1‑based page indices)
            Page page = doc.Pages[7];

            // Create a PNG device with a resolution of 300 DPI
            Resolution resolution = new Resolution(300);
            PngDevice pngDevice = new PngDevice(resolution)
            {
                // Set Verdana as the default font for rendering missing fonts
                RenderingOptions = new RenderingOptions { DefaultFontName = "Verdana" }
            };

            // Convert the page to PNG and save to the specified path
            pngDevice.Process(page, outputPath);
        }

        Console.WriteLine($"Seventh page saved as PNG to '{outputPath}'.");
    }
}
