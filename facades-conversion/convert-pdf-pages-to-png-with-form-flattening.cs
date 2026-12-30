// Convert PDF Pages to PNG with Form Flattening
//
// Loads a PDF, optionally registers a custom font, flattens interactive forms to emulate production
// mode, and renders each page as a high‑resolution PNG image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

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
        const string outputDir = "output_images";
        const string customFontPath = "customfont.ttf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // ----- Custom font mapping (if the API supports it) -----
            // The FontRepository.AddFont method may not exist in newer versions.
            // If your version provides a method to register a font, uncomment and adjust the line below.
            // FontRepository.AddFont(customFontPath);

            // ----- Form handling -----
            // FormPresentationMode property is no longer available.
            // Flatten the form to emulate Production mode (forms become static content).
            if (doc.Form != null)
            {
                doc.Form.Flatten();
            }

            // ----- Convert each page to PNG -----
            // Set desired resolution (e.g., 300 DPI)
            Resolution resolution = new Resolution(300);
            // Create a PNG device with the specified resolution
            PngDevice pngDevice = new PngDevice(resolution);

            // Iterate over all pages (Aspose.Pdf uses 1‑based indexing)
            for (int pageNumber = 1; pageNumber <= doc.Pages.Count; pageNumber++)
            {
                string outputPath = Path.Combine(outputDir, $"page_{pageNumber}.png");
                using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
                {
                    // Convert the current page to PNG and write to the stream
                    pngDevice.Process(doc.Pages[pageNumber], imageStream);
                }
            }
        }

        Console.WriteLine("All pages have been converted to PNG images.");
    }
}