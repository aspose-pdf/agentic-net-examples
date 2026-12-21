// Create PNG Thumbnails for PDF Pages
//
// Shows how to generate PNG thumbnail images for each page of a PDF with a fixed pixel width by
// calculating the required DPI using Aspose.Pdf.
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
        const string outputFolder = "Thumbnails";
        const int thumbWidthPx = 120; // desired thumbnail width in pixels

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf rule)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                Page page = pdfDoc.Pages[pageNum];

                // Page width is in points (1 point = 1/72 inch)
                double pageWidthPoints = page.PageInfo.Width;

                // Calculate resolution (dpi) needed to obtain the desired pixel width
                // pixels = points * dpi / 72  =>  dpi = pixels * 72 / points
                double dpi = thumbWidthPx * 72.0 / pageWidthPoints;

                // Create PNG device with calculated resolution; height will scale proportionally
                var pngDevice = new PngDevice(new Resolution((int)Math.Round(dpi), (int)Math.Round(dpi)))
                {
                    TransparentBackground = true // optional, makes background transparent
                };

                string thumbPath = Path.Combine(outputFolder, $"thumb_page_{pageNum}.png");

                // Save each page as a PNG thumbnail
                using (FileStream outStream = new FileStream(thumbPath, FileMode.Create, FileAccess.Write))
                {
                    pngDevice.Process(page, outStream);
                }

                Console.WriteLine($"Saved thumbnail: {thumbPath}");
            }
        }
    }
}
