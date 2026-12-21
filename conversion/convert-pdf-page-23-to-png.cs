// Convert 23rd PDF Page to PNG with Font Fallback
//
// The example loads a PDF, ensures it contains at least 23 pages, registers a Times New Roman
// fallback for missing fonts, and renders the 23rd page to a PNG image at 150 DPI.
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
        const string outputPath = "page23.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Register a fallback to Times New Roman for any missing font.
        // This replaces the obsolete FontRepository.DefaultFontName usage.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Times New Roman"));

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 23 pages (1‑based index)
                if (doc.Pages.Count < 23)
                {
                    Console.Error.WriteLine("Document contains fewer than 23 pages.");
                    return;
                }

                // Get the 23rd page
                Page page = doc.Pages[23];

                // Render at 150 DPI and save directly to PNG file
                Resolution resolution = new Resolution(150);
                PngDevice pngDevice = new PngDevice(resolution) { TransparentBackground = true };
                pngDevice.Process(page, outputPath);

                Console.WriteLine($"Page 23 saved as PNG to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
