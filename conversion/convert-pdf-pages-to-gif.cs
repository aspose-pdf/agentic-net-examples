// Convert PDF Pages to GIF Images
//
// Demonstrates how to load a PDF document and export each page as a separate GIF image using
// Aspose.Pdf's GifDevice with default resolution.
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
        const string outputDir = "GifPages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // GifDevice is a concrete image device and does NOT implement IDisposable.
                // It should be instantiated once (or per‑need) and reused.
                // The constructor requires a Resolution; 150 DPI is a common default.
                var gifDevice = new GifDevice(new Resolution(150));

                // Aspose.Pdf uses 1‑based page indexing
                for (int i = 1; i <= pdfDoc.Pages.Count; i++)
                {
                    string outPath = Path.Combine(outputDir, $"page_{i}.gif");

                    // Create a file stream for the GIF output (the only disposable resource here)
                    using (FileStream outStream = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                    {
                        // Convert the current page to GIF using the device
                        gifDevice.Process(pdfDoc.Pages[i], outStream);
                    }

                    Console.WriteLine($"Saved page {i} as GIF: {outPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
