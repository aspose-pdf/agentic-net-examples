// Render Second PDF Page to PNG with Font Fallback at 300 DPI
//
// Demonstrates how to render the second page of a PDF to a PNG image at 300 DPI using Aspose.Pdf,
// with Times New Roman set as a fallback font for any missing fonts.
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
        const string inputPdfPath = "input.pdf";
        const string outputPngPath = "page2.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Register Times New Roman as a fallback for any missing font.
        // The wildcard "*" applies the substitution to all fonts that cannot be resolved.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Times New Roman"));

        using (Document doc = new Document(inputPdfPath))
        {
            // Verify that the PDF contains at least two pages.
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a second page.");
                return;
            }

            // Aspose.Pdf uses 1‑based indexing; page 2 is the second page.
            Page page = doc.Pages[2];

            // Define a 300 DPI resolution for rasterization.
            Resolution resolution = new Resolution(300);
            PngDevice pngDevice = new PngDevice(resolution);

            // Render the page to a PNG file.
            using (FileStream imageStream = new FileStream(outputPngPath, FileMode.Create))
            {
                pngDevice.Process(page, imageStream);
            }
        }

        Console.WriteLine($"Second page rendered to PNG at 300 DPI: {outputPngPath}");
    }
}
