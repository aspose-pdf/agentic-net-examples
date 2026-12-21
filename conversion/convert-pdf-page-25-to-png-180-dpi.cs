// Convert PDF Page 25 to PNG with Arial Font and 180 DPI
//
// Shows how to extract the 25th page of a PDF and render it as a PNG image at 180 DPI, using Arial
// as a fallback font.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "page25.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Register Arial as a fallback for any missing fonts
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

        // Create a PNG device with 180 DPI resolution
        var pngDevice = new PngDevice(new Resolution(180));

        using (Document doc = new Document(inputPath))
        {
            // Verify the document contains at least 25 pages (1‑based indexing)
            if (doc.Pages.Count < 25)
            {
                Console.Error.WriteLine("The PDF has fewer than 25 pages.");
                return;
            }

            // Retrieve the 25th page
            Page page = doc.Pages[25];

            // Export the page to PNG using the device
            pngDevice.Process(page, outputPath);
        }

        Console.WriteLine($"Page 25 saved as PNG to '{outputPath}'.");
    }
}
