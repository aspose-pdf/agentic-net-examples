// Convert PDF Pages to GIF Images While Preserving Original Size
//
// The example loads a PDF, iterates through each page, calculates pixel dimensions based on the
// page size and a chosen DPI, and saves each page as a GIF image with the same dimensions as the
// original PDF page.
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
        const string outputFolder = "GifPages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int pageIndex = 1; pageIndex <= pdfDoc.Pages.Count; pageIndex++)
            {
                Page page = pdfDoc.Pages[pageIndex];

                // Original page size in points (1 point = 1/72 inch)
                double pageWidthPt = page.PageInfo.Width;
                double pageHeightPt = page.PageInfo.Height;

                // Choose a resolution (dots per inch). Higher values give higher quality.
                const int resolutionDpi = 96;

                // Convert page size from points to pixels at the chosen resolution
                int pixelWidth = (int)Math.Ceiling(pageWidthPt * resolutionDpi / 72.0);
                int pixelHeight = (int)Math.Ceiling(pageHeightPt * resolutionDpi / 72.0);

                // Create a GIF device with the calculated dimensions and resolution.
                // Devices are concrete but do NOT implement IDisposable, so we do NOT wrap them in a using block.
                var gifDevice = new GifDevice(pixelWidth, pixelHeight, new Resolution(resolutionDpi));

                string outputImagePath = Path.Combine(outputFolder, $"Page_{pageIndex}.gif");

                // Write the image to a file stream (the stream must be disposed).
                using (FileStream imageStream = new FileStream(outputImagePath, FileMode.Create))
                {
                    gifDevice.Process(page, imageStream);
                }

                Console.WriteLine($"Saved page {pageIndex} as GIF: {outputImagePath}");
            }
        }

        Console.WriteLine("PDF to GIF conversion completed.");
    }
}
