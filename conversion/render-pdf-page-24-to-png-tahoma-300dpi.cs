// Render 24th PDF Page to PNG with Tahoma at 300 DPI
//
// Loads a PDF, substitutes missing fonts with Tahoma, verifies the document has at least 24 pages,
// and renders page 24 to a PNG image at 300 DPI using Aspose.Pdf.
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
        const string outputPath = "page24.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Ensure the Tahoma font is available. Register it via a substitution rule.
            string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            string tahomaPath = Path.Combine(fontsFolder, "tahoma.ttf");
            if (File.Exists(tahomaPath))
            {
                // Register the font with the global FontRepository using a substitution.
                // The "*" pattern means any missing font will be replaced with Tahoma.
                FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", tahomaPath));
            }

            // Verify that the document has at least 24 pages (1‑based indexing).
            if (doc.Pages.Count < 24)
            {
                Console.Error.WriteLine($"Document contains only {doc.Pages.Count} pages; page 24 does not exist.");
                return;
            }

            // Create a PNG device with 300 DPI resolution (horizontal and vertical).
            var pngDevice = new PngDevice(300, 300);

            // Render page 24 to a memory stream.
            using (MemoryStream imageStream = new MemoryStream())
            {
                pngDevice.Process(doc.Pages[24], imageStream);
                // Write the PNG bytes to the output file.
                File.WriteAllBytes(outputPath, imageStream.ToArray());
            }
        }

        Console.WriteLine($"Page 24 rendered to PNG at 300 DPI: {outputPath}");
    }
}
