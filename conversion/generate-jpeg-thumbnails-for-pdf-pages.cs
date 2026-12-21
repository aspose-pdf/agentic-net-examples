// Generate JPEG Thumbnails for PDF Pages
//
// Loads a PDF document, computes the DPI needed to render each page at a 120‑pixel width, and saves
// each page as a JPEG thumbnail.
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

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                Page page = pdfDoc.Pages[pageNum];

                // Page width is in points (1 point = 1/72 inch)
                double pageWidthPoints = page.PageInfo.Width;

                // Desired thumbnail width in pixels
                const int thumbWidthPx = 120;

                // Compute DPI so that the rendered image width equals thumbWidthPx
                // DPI = (desiredPixels * 72) / pageWidthPoints
                double dpiDouble = (thumbWidthPx * 72.0) / pageWidthPoints;
                int dpi = (int)Math.Round(dpiDouble);

                // Create a JPEG device with the calculated resolution (horizontal & vertical DPI are the same)
                JpegDevice jpegDevice = new JpegDevice(new Resolution(dpi, dpi));

                // Prepare output file path
                string thumbPath = Path.Combine(outputFolder, $"page_{pageNum}.jpg");

                // Render the page to JPEG and write to file
                using (FileStream outStream = new FileStream(thumbPath, FileMode.Create, FileAccess.Write))
                {
                    jpegDevice.Process(page, outStream);
                }

                Console.WriteLine($"Thumbnail saved: {thumbPath}");
            }
        }
    }
}
