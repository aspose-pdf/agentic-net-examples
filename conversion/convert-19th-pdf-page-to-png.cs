// Convert PDF Page to PNG with Courier New Font Substitution
//
// Demonstrates how to render a specific PDF page (page 19) to a PNG image at 300 DPI while
// substituting missing fonts with Courier New using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text; // for SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "page19.png";
        const int pageNumber = 19;      // 1‑based page index
        const int resolutionDpi = 300;  // DPI

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Register a font substitution so that any missing glyphs fall back to Courier New.
        // SimpleFontSubstitution replaces a specific missing font; using a common font name
        // (e.g., "Helvetica") covers typical cases where the source PDF does not embed a font.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Courier New"));

        using (Document doc = new Document(inputPath))
        {
            // Verify that the requested page exists
            if (pageNumber < 1 || pageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {pageNumber} is out of range. Document has {doc.Pages.Count} pages.");
                return;
            }

            // Create a PNG device with the desired DPI (Resolution object required)
            var pngDevice = new PngDevice(new Resolution(resolutionDpi));

            // Convert the specified page to PNG and write to the output file
            using (FileStream imageStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                pngDevice.Process(doc.Pages[pageNumber], imageStream);
            }
        }

        Console.WriteLine($"Page {pageNumber} saved as PNG to '{outputPath}'.");
    }
}
