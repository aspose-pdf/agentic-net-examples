// Render Fourth PDF Page to PNG with Times New Roman Font
//
// Shows how to load a PDF, substitute missing fonts with Times New Roman, and render the fourth
// page to a PNG image at 300 DPI using Aspose.Pdf.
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
        const string outputPath = "page4.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Register Times New Roman as a fallback for any missing font during rendering.
        // The wildcard "*" matches all missing fonts.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Times New Roman"));

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least four pages (1‑based indexing).
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document contains fewer than 4 pages.");
                return;
            }

            // Retrieve the fourth page.
            Page page = doc.Pages[4];

            // Create a PNG device with 300 DPI resolution.
            PngDevice pngDevice = new PngDevice(new Resolution(300));

            // Render the page to a PNG file.
            using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
            {
                pngDevice.Process(page, imageStream);
            }
        }

        Console.WriteLine($"Page 4 has been rendered to PNG at 300 DPI: {outputPath}");
    }
}
