// Render PDF Page to High-Resolution PNG
//
// Demonstrates loading a PDF with Aspose.Pdf, converting a page to a bitmap at 300 DPI, and saving
// it as a high‑resolution PNG image.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPngPath = "page1_highres.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the document has at least one page
            if (pdfDoc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF does not contain any pages.");
                return;
            }

            // Choose the first page (1‑based indexing)
            Page page = pdfDoc.Pages[1];

            // Calculate bitmap size for 300 DPI
            int width = (int)(page.PageInfo.Width * 300 / 72);
            int height = (int)(page.PageInfo.Height * 300 / 72);

            // Create a Resolution object (300 DPI)
            Resolution resolution = new Resolution(300);

            // PngDevice does not expose a BackgroundColor property. The default background is white.
            // If a transparent background is required, set TransparentBackground = true.
            PngDevice pngDevice = new PngDevice(width, height, resolution);

            // Render the page to a PNG stream and write it to a file.
            using (FileStream outStream = new FileStream(outputPngPath, FileMode.Create, FileAccess.Write))
            {
                pngDevice.Process(page, outStream);
            }

            Console.WriteLine($"Page rendered to high‑resolution PNG: {outputPngPath}");
        }
    }
}
