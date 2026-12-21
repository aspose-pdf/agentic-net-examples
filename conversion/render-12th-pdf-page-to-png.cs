// Render 12th PDF Page to PNG with Impact Font at 300 DPI
//
// Loads a PDF, substitutes missing fonts with Impact, and renders the 12th page to a PNG image at
// 300 DPI.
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
        const string outputPath = "page12.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Substitute missing fonts with Impact (default font for rendering)
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", "Impact"));
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times New Roman", "Impact"));
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Impact"));
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Courier", "Impact"));
            // Add additional substitutions here if required.

            // Verify the document has at least 12 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document contains fewer than 12 pages.");
                return;
            }

            // Get the 12th page
            Page page = doc.Pages[12];

            // Create a PNG device with 300 DPI resolution
            Resolution resolution = new Resolution(300);
            PngDevice pngDevice = new PngDevice(resolution);

            // Render the page to a PNG file
            using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
            {
                pngDevice.Process(page, imageStream);
            }
        }

        Console.WriteLine($"Page 12 rendered to PNG at 300 DPI: {outputPath}");
    }
}
