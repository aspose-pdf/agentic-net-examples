// Convert PDF Page 29 to PNG with Lucida Console Font at 250 DPI
//
// Demonstrates how to render the 29th page of a PDF as a PNG image at 250 DPI while substituting
// missing glyphs with the Lucida Console font.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text; // for FontRepository and SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "page29.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Register a substitution so that any missing glyphs are rendered with Lucida Console
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Lucida Console", "Lucida Console"));

            using (var doc = new Document(inputPath))
            {
                // Verify the document contains at least 29 pages (1‑based indexing)
                if (doc.Pages.Count < 29)
                {
                    Console.Error.WriteLine("The document has fewer than 29 pages.");
                    return;
                }

                // Create a PNG device with 250 DPI resolution
                var pngDevice = new PngDevice(new Resolution(250));

                // Convert the 29th page to PNG and write to a file stream
                using (var imageStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    pngDevice.Process(doc.Pages[29], imageStream);
                }
            }

            Console.WriteLine($"Page 29 successfully saved as PNG to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
