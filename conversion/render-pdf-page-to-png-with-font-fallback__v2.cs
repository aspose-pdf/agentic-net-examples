// Render 26th PDF Page to PNG with Font Fallback
//
// Shows how to render the 26th page of a PDF to a PNG image at 300 DPI while applying a Times New
// Roman fallback for any missing fonts using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text; // For FontRepository and SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "page26.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Register a fallback to Times New Roman for any missing font.
        // The wildcard "*" applies to all fonts that cannot be resolved.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Times New Roman"));

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 26 pages (1‑based indexing)
                if (doc.Pages.Count < 26)
                {
                    Console.Error.WriteLine("Document contains fewer than 26 pages.");
                    return;
                }

                // Create a PNG device with 300 DPI resolution
                Resolution resolution = new Resolution(300);
                PngDevice pngDevice = new PngDevice(resolution);

                // Render page 26 to PNG
                pngDevice.Process(doc.Pages[26], outputPath);
            }

            Console.WriteLine($"Page 26 rendered to PNG at '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
