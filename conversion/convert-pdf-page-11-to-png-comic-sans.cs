// Convert PDF Page 11 to PNG with Comic Sans Font
//
// Demonstrates rendering the 11th page of a PDF document to a PNG image at 300 DPI while
// registering Comic Sans MS as a substitution font.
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
        const string outputPath = "page11.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Register Comic Sans MS as a substitution font. If the font is not installed on the system,
        // provide the full path to the .ttf file instead of just the font name.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Comic Sans MS", "Comic Sans MS"));

        using (Document doc = new Document(inputPath))
        {
            const int pageNumber = 11; // 1‑based page number for the 11th page
            if (pageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document contains only {doc.Pages.Count} pages; cannot extract page {pageNumber}.");
                return;
            }

            // Create a PNG device with a resolution of 300 DPI.
            var resolution = new Resolution(300);
            var pngDevice = new PngDevice(resolution);

            // Render the selected page to a PNG file.
            using (FileStream imageStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                pngDevice.Process(doc.Pages[pageNumber], imageStream);
            }
        }

        Console.WriteLine($"Page 11 saved as PNG to '{outputPath}'.");
    }
}
