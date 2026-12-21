// Create JPEG Thumbnails of PDF Pages (80 px Height)
//
// The example loads a PDF, calculates the DPI needed to render each page at an 80‑pixel height, and
// saves each page as a separate JPEG thumbnail using Aspose.Pdf.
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
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int pageIndex = 1; pageIndex <= pdfDoc.Pages.Count; pageIndex++)
            {
                Page page = pdfDoc.Pages[pageIndex];

                // Page height is in points (1 point = 1/72 inch)
                double pageHeightPoints = page.PageInfo.Height;

                // Desired pixel height = 80. Compute resolution (dpi) to achieve this height.
                // pixels = points * (dpi / 72)  =>  dpi = pixels * 72 / points
                double resolutionDpiDouble = 80.0 * 72.0 / pageHeightPoints;
                // Resolution constructor expects an int, so cast/round appropriately.
                int resolutionDpi = (int)Math.Ceiling(resolutionDpiDouble);

                // Create a JPEG device with the calculated resolution and a quality setting.
                // JpegDevice does NOT implement IDisposable, so do NOT wrap it in a using block.
                Resolution resolution = new Resolution(resolutionDpi);
                JpegDevice jpegDevice = new JpegDevice(resolution, 90);

                string outputPath = Path.Combine(outputFolder, $"page_{pageIndex}.jpg");

                // Save each page as a separate JPEG file
                using (FileStream outStream = File.Create(outputPath))
                {
                    jpegDevice.Process(page, outStream);
                }

                Console.WriteLine($"Saved thumbnail for page {pageIndex} to '{outputFolder}\\page_{pageIndex}.jpg'");
            }
        }
    }
}
