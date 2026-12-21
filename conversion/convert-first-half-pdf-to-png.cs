// Convert First Half of PDF Pages to PNG Images at 200 DPI
//
// Loads a PDF, extracts the first half of its pages, and saves each page as a 200 DPI PNG image
// using Aspose.Pdf.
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
        const string outputFolder = "PageImages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Determine the number of pages to process (first half)
            int totalPages = pdfDoc.Pages.Count;
            int halfPages = totalPages / 2; // integer division, discards remainder

            // Create a PNG rasterizer with 200 DPI resolution
            Resolution resolution = new Resolution(200);
            PngDevice pngDevice = new PngDevice(resolution);

            // Iterate using 1‑based page indexing
            for (int pageNumber = 1; pageNumber <= halfPages; pageNumber++)
            {
                Page page = pdfDoc.Pages[pageNumber];

                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.png");

                // Save each page as a PNG image
                using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
                {
                    pngDevice.Process(page, imageStream);
                }

                Console.WriteLine($"Saved page {pageNumber} as PNG to '{outputPath}'.");
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}