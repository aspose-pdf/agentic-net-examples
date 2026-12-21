// Convert PDF Pages to High-Resolution JPEG Images
//
// Shows how to render each page of a PDF document to a 720 DPI JPEG image using Aspose.Pdf.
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

        // Verify input file exists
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
            // Define a 720 DPI resolution
            Resolution resolution = new Resolution(720);

            // Create a JPEG device that will render pages at the specified resolution
            JpegDevice jpegDevice = new JpegDevice(resolution);

            // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
            for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
            {
                // Construct the output file name for each page
                string outputPath = Path.Combine(outputDir, $"page_{pageNumber}.jpg");

                // Render the current page to a high‑resolution JPEG image
                jpegDevice.Process(pdfDoc.Pages[pageNumber], outputPath);
            }
        }

        Console.WriteLine("All pages have been saved as high‑resolution JPEG images.");
    }
}