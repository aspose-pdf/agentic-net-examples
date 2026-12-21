// Create GIF Thumbnails from PDF Pages
//
// Generates GIF thumbnail images for each page of a PDF, scaling them to a target height of 80
// pixels.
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
        const string inputPdf = "input.pdf";
        const string outputDir = "Thumbnails";
        const int desiredHeightPx = 80; // target thumbnail height in pixels

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Iterate over each page (1‑based indexing)
            for (int pageNumber = 1; pageNumber <= doc.Pages.Count; pageNumber++)
            {
                Page page = doc.Pages[pageNumber];

                // Page height is expressed in points (1 point = 1/72 inch).
                // Compute a resolution that will render the page to the desired pixel height.
                double pageHeightPoints = page.Rect.Height;
                // resolution (dpi) = desiredPixels * 72 / pageHeightPoints
                int dpi = (int)Math.Round(desiredHeightPx * 72.0 / pageHeightPoints);
                var resolution = new Resolution(dpi);

                // GifDevice is a concrete, non‑disposable type – instantiate it directly.
                var gifDevice = new GifDevice(resolution);

                // Build the output file path.
                string outputPath = Path.Combine(outputDir, $"page_{pageNumber}.gif");

                // Process the page directly into a file stream.
                using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    gifDevice.Process(page, fs);
                }
            }
        }

        Console.WriteLine("GIF thumbnails created successfully.");
    }
}
