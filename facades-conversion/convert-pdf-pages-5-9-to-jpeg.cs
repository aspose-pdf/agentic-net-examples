// Convert PDF Pages 5-9 to JPEG Images
//
// Demonstrates loading a PDF with Aspose.Pdf, selecting a specific page range, and converting each
// page to a JPEG image using JpegDevice.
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
        const string inputPdf = "input.pdf";
        const string outputDir = "JpegPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document.
        Document pdfDocument = new Document(inputPdf);

        // Define the page range.
        int startPage = 5;
        int endPage   = 9;
        // Ensure the range does not exceed the actual page count.
        endPage = Math.Min(endPage, pdfDocument.Pages.Count);

        // Set the desired resolution (DPI) for the JPEG output.
        Resolution resolution = new Resolution(150);
        // ImageQuality is optional; 100 = best quality.
        JpegDevice jpegDevice = new JpegDevice(resolution, 100);

        for (int pageNumber = startPage; pageNumber <= endPage; pageNumber++)
        {
            string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.jpg");
            using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
            {
                jpegDevice.Process(pdfDocument.Pages[pageNumber], fs);
            }
            Console.WriteLine($"Saved page {pageNumber} as JPEG to '{outPath}'.");
        }
    }
}
