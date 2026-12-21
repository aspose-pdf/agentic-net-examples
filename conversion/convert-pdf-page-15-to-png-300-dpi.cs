// Convert 15th PDF Page to PNG at 300 DPI
//
// Loads a PDF, substitutes missing fonts with Arial, and renders the 15th page to a PNG image using
// a 300 DPI resolution.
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
        const string outputPath = "page15.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Register Arial as a fallback for any missing font
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

            using (Document doc = new Document(inputPath))
            {
                // Verify that the document contains at least 15 pages
                if (doc.Pages.Count < 15)
                {
                    Console.Error.WriteLine("The PDF has fewer than 15 pages.");
                    return;
                }

                // Configure the PNG device with 300 DPI resolution
                Resolution resolution = new Resolution(300);
                PngDevice pngDevice = new PngDevice(resolution);

                // Export only the 15th page (pages are 1‑based)
                pngDevice.Process(doc.Pages[15], outputPath);
            }

            Console.WriteLine($"Page 15 saved as PNG to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
