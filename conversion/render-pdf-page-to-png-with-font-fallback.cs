// Render Sixth PDF Page to PNG with Times New Roman Fallback
//
// Loads a PDF, registers a fallback to Times New Roman for missing fonts, and renders the sixth
// page to a 300 DPI PNG image.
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
        const string outputPath = "page6.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Register a fallback to Times New Roman for any missing font.
        // The asterisk "*" matches all font names that are not found.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Times New Roman"));

        try
        {
            // Load the PDF inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least six pages (1‑based indexing).
                if (doc.Pages.Count < 6)
                {
                    Console.Error.WriteLine("The PDF does not contain a sixth page.");
                    return;
                }

                // Retrieve the sixth page.
                Page page = doc.Pages[6];

                // Create a PNG device with a resolution of 300 DPI.
                Resolution resolution = new Resolution(300);
                PngDevice pngDevice = new PngDevice(resolution);

                // Render the page to a PNG file.
                using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    pngDevice.Process(page, outStream);
                }

                Console.WriteLine($"Page 6 rendered to PNG at '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
