// Convert PDF Pages to PNG Images at 300 DPI
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating through its pages, and converting each page
// to a 300‑DPI PNG file saved sequentially.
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
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "Pages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Create a PNG device with 300 DPI (devices are not IDisposable, so no using block)
            var pngDevice = new PngDevice(new Resolution(300))
            {
                TransparentBackground = true // optional, makes background transparent
            };

            // Aspose.Pdf uses 1‑based page indexing
            for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
            {
                string outputPath = Path.Combine(outputFolder, $"page_{pageNumber}.png");
                // Dispose only the stream; the device does not need disposal
                using (FileStream imageStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    pngDevice.Process(pdfDoc.Pages[pageNumber], imageStream);
                }
            }
        }

        Console.WriteLine("All pages have been converted to PNG images at 300 DPI.");
    }
}
