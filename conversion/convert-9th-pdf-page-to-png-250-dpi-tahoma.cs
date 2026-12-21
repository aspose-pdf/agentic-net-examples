// Convert PDF Page 9 to PNG with Tahoma Font
//
// Loads a PDF, registers Tahoma as a fallback font, and renders the ninth page to a PNG image at
// 250 DPI.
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
        const string outputPath = "page9.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Register Tahoma as a fallback for any missing fonts.
            // The wildcard "*" matches any font that cannot be resolved.
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Tahoma"));

            // Verify that the document has at least 9 pages (1‑based indexing)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The PDF does not contain a ninth page.");
                return;
            }

            // Retrieve the ninth page
            Page page = doc.Pages[9];

            // Create a PNG device with a resolution of 250 DPI
            Resolution resolution = new Resolution(250);
            PngDevice pngDevice = new PngDevice(resolution);

            // Render and save the page as a PNG image
            pngDevice.Process(page, outputPath);
        }

        Console.WriteLine($"Page 9 has been saved as PNG to '{outputPath}'.");
    }
}
