// Convert 13th PDF Page to PNG with Font Substitution
//
// Loads a PDF, substitutes missing fonts with Lucida Console, and renders the thirteenth page as a
// PNG image at 180 DPI.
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
        const string outputPath = "page13.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Substitute missing fonts with Lucida Console.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Lucida Console"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times-Roman", "Lucida Console"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", "Lucida Console"));

        // Load the PDF document.
        using (Document doc = new Document(inputPath))
        {
            // Ensure the PDF has at least 13 pages.
            if (doc.Pages.Count < 13)
            {
                Console.Error.WriteLine("The document contains fewer than 13 pages.");
                return;
            }

            // Create a PNG device with 180 DPI (devices are not IDisposable, so no using).
            var pngDevice = new PngDevice(new Resolution(180));

            // Render the 13th page to a PNG file.
            using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
            {
                pngDevice.Process(doc.Pages[13], imageStream);
            }
        }

        Console.WriteLine($"Page 13 has been saved as PNG to '{outputPath}'.");
    }
}
