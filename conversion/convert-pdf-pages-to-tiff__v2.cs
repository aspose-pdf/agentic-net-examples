// Convert PDF Pages to TIFF Images
//
// Shows how to load a PDF with Aspose.Pdf, iterate through its pages, and save each page as an
// individual TIFF file using TiffDevice with default resolution.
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
        const string outputDir = "TiffPages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // TiffDevice does NOT implement IDisposable – instantiate it once and reuse.
                // The constructor expects a Resolution (default 300 DPI is typical).
                var tiffDevice = new TiffDevice(new Resolution(300));

                // Aspose.Pdf uses 1‑based page indexing
                for (int i = 1; i <= pdfDoc.Pages.Count; i++)
                {
                    string outPath = Path.Combine(outputDir, $"page_{i}.tiff");

                    // Create a file stream for the TIFF output (the stream *is* disposable)
                    using (FileStream outStream = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                    {
                        // Convert the current page to TIFF using the page‑stream overload
                        tiffDevice.Process(pdfDoc.Pages[i], outStream);
                    }

                    Console.WriteLine($"Saved page {i} as TIFF → {outPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
