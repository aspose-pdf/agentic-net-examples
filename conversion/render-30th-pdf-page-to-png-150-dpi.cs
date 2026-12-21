// Render PDF Page to PNG with Times New Roman Font at 150 DPI
//
// Loads a PDF, substitutes missing fonts with Times New Roman, and renders the 30th page to a PNG
// image using a 150 DPI resolution.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "page30.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block (document-disposal-with-using rule)
        using (Document doc = new Document(inputPath))
        {
            // Ensure missing fonts fall back to Times New Roman.
            // Aspose.Pdf no longer exposes Document.DefaultFontName; use FontRepository substitution instead.
            // This will map any missing font to Times New Roman (which is typically available).
            Aspose.Pdf.Text.FontRepository.Substitutions.Add(
                new Aspose.Pdf.Text.SimpleFontSubstitution("*", "Times New Roman"));

            // Page indexing in Aspose.Pdf is 1‑based (page-indexing-one-based rule)
            const int pageNumber = 30;
            if (pageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            // Set the resolution to 150 DPI
            Resolution resolution = new Resolution(150);

            // Create a PNG device with the desired resolution
            PngDevice pngDevice = new PngDevice(resolution);

            // Render the specified page to a PNG file
            using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
            {
                pngDevice.Process(doc.Pages[pageNumber], imageStream);
            }

            Console.WriteLine($"Page {pageNumber} rendered to PNG at 150 DPI: {outputPath}");
        }
    }
}
