// Render PDF Page 18 to PNG with Times New Roman at 300 DPI
//
// Shows how to load a PDF, apply a Times New Roman fallback font, and render the 18th page to a PNG
// image at 300 DPI using Aspose.Pdf.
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
        const string outputPath = "page18.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure Times New Roman is used for any missing fonts by adding a substitution.
            // This does not affect already embedded fonts but guarantees a fallback.
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Times New Roman"));

            // Verify the document contains at least 18 pages (pages are 1‑based)
            if (doc.Pages.Count < 18)
            {
                Console.Error.WriteLine("The document has fewer than 18 pages.");
                return;
            }

            // Retrieve the 18th page (1‑based indexing)
            Page page = doc.Pages[18];

            // Create a PNG device with a resolution of 300 DPI
            // PngDevice does not implement IDisposable, so we do not use a using statement.
            var pngDevice = new PngDevice(new Resolution(300));
            pngDevice.Process(page, outputPath);
        }

        Console.WriteLine($"Page 18 rendered to PNG at 300 DPI: {outputPath}");
    }
}
