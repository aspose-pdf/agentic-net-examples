// Render PDF Page 22 to PNG with Georgia Font at 200 DPI
//
// Loads a PDF, substitutes missing fonts with Georgia, and renders the 22nd page to a PNG image at
// 200 DPI using Aspose.Pdf.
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
        const string outputPath = "page22.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Substitute missing fonts with Georgia (default font for any missing reference)
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Georgia"));
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times-Roman", "Georgia"));
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Courier", "Georgia"));

            // Verify the document contains at least 22 pages (1‑based indexing)
            if (doc.Pages.Count < 22)
            {
                Console.Error.WriteLine("The document has fewer than 22 pages.");
                return;
            }

            // Retrieve the 22nd page (Aspose.Pdf uses 1‑based page indices)
            Page page = doc.Pages[22];

            // Create a PNG device with a resolution of 200 DPI
            Resolution resolution = new Resolution(200);
            PngDevice pngDevice = new PngDevice(resolution);

            // Render the page to a PNG file
            pngDevice.Process(page, outputPath);
        }

        Console.WriteLine($"Page 22 rendered to PNG at 200 DPI: {outputPath}");
    }
}
