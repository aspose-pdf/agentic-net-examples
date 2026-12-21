// Render 8th PDF Page to PNG with Georgia Font at 300 DPI
//
// Loads a PDF, substitutes missing fonts with Georgia, and renders the eighth page to a PNG image
// at 300 DPI using Aspose.Pdf.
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
        const string outputPath = "page8.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Register Georgia as a fallback for any missing font.
        // SimpleFontSubstitution maps a font name (or wildcard) to a font file or system font.
        // Using "*" ensures that any font not found will be substituted with Georgia.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Georgia"));

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least 8 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The document contains fewer than 8 pages.");
                return;
            }

            // Retrieve the 8th page
            Page page = doc.Pages[8];

            // Define a 300 DPI resolution
            Resolution resolution = new Resolution(300);

            // Create a PNG device with the specified resolution
            PngDevice pngDevice = new PngDevice(resolution);

            // Render the page to a PNG file
            pngDevice.Process(page, outputPath);
        }

        Console.WriteLine($"Page 8 has been rendered to PNG at 300 DPI: {outputPath}");
    }
}
