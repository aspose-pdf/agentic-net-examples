// Convert PDF Pages to JPEG Images
//
// Demonstrates loading a PDF with Aspose.Pdf, setting a resolution, and rendering the first five
// pages as JPEG files saved to an output directory.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "Images";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF document
        Document pdfDocument = new Document(inputPath);

        // Define the resolution for the output images (e.g., 150 DPI)
        Resolution resolution = new Resolution(150);

        // JpegDevice constructor accepts resolution and JPEG quality (0‑100).
        // No need to set Quality or CoordinateType properties separately.
        JpegDevice jpegDevice = new JpegDevice(resolution, 90);

        // Convert pages 1‑5 to JPEG images (or up to the actual page count)
        for (int pageNumber = 1; pageNumber <= 5 && pageNumber <= pdfDocument.Pages.Count; pageNumber++)
        {
            using (MemoryStream imageStream = new MemoryStream())
            {
                // Render the specific page into the memory stream
                jpegDevice.Process(pdfDocument.Pages[pageNumber], imageStream);

                // Write the JPEG bytes to a file
                string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.jpg");
                File.WriteAllBytes(outPath, imageStream.ToArray());
                Console.WriteLine($"Saved {outPath}");
            }
        }
    }
}
