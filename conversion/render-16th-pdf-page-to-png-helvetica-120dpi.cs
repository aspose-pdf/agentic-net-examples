// Render 16th PDF Page to PNG with Helvetica Font
//
// Loads a PDF, substitutes missing fonts with Helvetica, verifies a 16th page exists, and renders
// that page to a PNG image at 120 DPI.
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
        const string outputPath = "page16.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Substitute any missing fonts with Helvetica. This is the supported way to set a
        // default font in the current Aspose.Pdf API (Document.DefaultFont does not exist).
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Helvetica"));

        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least 16 pages (1‑based indexing)
            if (doc.Pages.Count < 16)
            {
                Console.Error.WriteLine("The document does not contain a 16th page.");
                return;
            }

            // Create a PNG device with a resolution of 120 DPI
            Resolution resolution = new Resolution(120);
            PngDevice pngDevice = new PngDevice(resolution);

            // Render page 16 to a PNG file
            using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
            {
                pngDevice.Process(doc.Pages[16], imageStream);
            }
        }

        Console.WriteLine($"Page 16 rendered to PNG at 120 DPI: {outputPath}");
    }
}
