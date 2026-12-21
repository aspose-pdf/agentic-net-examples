// Convert PDF Pages to TIFF Images Preserving Page Size
//
// Demonstrates loading a PDF, iterating its pages, and saving each page as a TIFF image while
// keeping the original page dimensions by using a 72 DPI resolution.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices; // TiffDevice for image conversion

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "TiffPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                Page page = pdfDoc.Pages[pageNum];

                // Preserve original page dimensions:
                // TiffDevice respects the page size at the specified resolution.
                // Setting Resolution to 72 DPI keeps the image size equal to the page size in points.
                var tiffDevice = new TiffDevice(new Resolution(72));

                string outputPath = Path.Combine(outputDir, $"Page_{pageNum}.tiff");

                // Save each page as a TIFF image
                using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
                {
                    tiffDevice.Process(page, imageStream);
                }
            }
        }

        Console.WriteLine($"PDF pages have been converted to TIFF images in '{outputDir}'.");
    }
}
