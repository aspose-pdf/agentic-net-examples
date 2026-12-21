// Render 20th PDF Page to PNG with Font Fallback
//
// Demonstrates how to render the 20th page of a PDF to a PNG image at 300 DPI while substituting
// missing fonts with Times New Roman using Aspose.Pdf.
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
        const string outputPath = "page20.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Register a font substitution so that missing fonts fall back to Times New Roman.
        // Aspose.Pdf does not expose a DefaultFontName property; the recommended way is to
        // add a SimpleFontSubstitution to the global FontRepository.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", "Times New Roman"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Times New Roman"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Courier", "Times New Roman"));

        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least 20 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 20)
            {
                Console.Error.WriteLine("The document contains fewer than 20 pages.");
                return;
            }

            // Create a PNG device with 300 DPI resolution
            var resolution = new Resolution(300);
            var pngDevice = new PngDevice(resolution);

            // Render the 20th page to a PNG file
            pngDevice.Process(doc.Pages[20], outputPath);
        }

        Console.WriteLine($"Page 20 rendered to PNG at 300 DPI: {outputPath}");
    }
}
