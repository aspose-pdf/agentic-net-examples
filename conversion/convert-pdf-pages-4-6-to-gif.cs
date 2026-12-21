// Convert PDF Pages 4-6 to GIF at 300 DPI
//
// Demonstrates loading a PDF with Aspose.Pdf, selecting pages 4 through 6, and converting each page
// to a 300 DPI GIF image saved in an output folder.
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
        const string outputFolder = "output_gifs";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Verify that pages 4‑6 exist (Aspose.Pdf uses 1‑based indexing)
                int startPage = 4;
                int endPage = 6;
                if (doc.Pages.Count < endPage)
                {
                    Console.Error.WriteLine($"Document contains only {doc.Pages.Count} pages; cannot process pages {startPage}-{endPage}.");
                    return;
                }

                // Set the desired resolution (300 DPI)
                Resolution resolution = new Resolution(300);

                // GifDevice does NOT implement IDisposable, so instantiate it without a using block
                GifDevice gifDevice = new GifDevice(resolution);

                // Iterate over pages 4‑6 and convert each to a GIF file
                for (int i = startPage; i <= endPage; i++)
                {
                    string outputPath = Path.Combine(outputFolder, $"page_{i}.gif");
                    // Convert the current page to a GIF image
                    gifDevice.Process(doc.Pages[i], outputPath);
                }
            }

            Console.WriteLine($"Pages 4‑6 have been saved as GIFs in '{outputFolder}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}