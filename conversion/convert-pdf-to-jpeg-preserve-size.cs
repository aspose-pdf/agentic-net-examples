// Convert PDF Pages to JPEG Images with Preserved Dimensions
//
// Loads a PDF document, creates a JpegDevice with a specified DPI, and renders each page to a JPEG
// file while preserving the original page size.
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
        const string inputPdf = "input.pdf";
        const string outputDir = "OutputImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Desired DPI for image conversion – higher DPI yields larger pixel dimensions
        const int dpi = 300;
        const int jpegQuality = 90; // 0‑100, higher = better quality

        // Load the PDF document (Document implements IDisposable, so we use a using block)
        using (Document pdfDoc = new Document(inputPdf))
        {
            // JpegDevice is a concrete image device. It does NOT implement IDisposable, so we do NOT wrap it in a using.
            // The constructor accepts a Resolution (which holds DPI) and an optional quality value.
            JpegDevice jpegDevice = new JpegDevice(new Resolution(dpi), jpegQuality);

            // Iterate through all pages (1‑based indexing as required by Aspose.Pdf)
            for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
            {
                Page page = pdfDoc.Pages[pageNumber];

                // Build the output file path for the current page
                string outputPath = Path.Combine(outputDir, $"Page_{pageNumber}.jpg");

                // Create a FileStream for the JPEG output. The stream is disposable, so we use a using block.
                using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    // Render the page into the JPEG stream. The device uses the DPI supplied in the constructor
                    // to calculate the pixel dimensions, preserving the original page size.
                    jpegDevice.Process(page, outStream);
                }
            }
        }

        Console.WriteLine($"PDF pages have been converted to JPEG images in '{outputDir}'.");
    }
}
