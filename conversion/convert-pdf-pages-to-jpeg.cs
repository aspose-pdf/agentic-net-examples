// Convert PDF Pages to JPEG Images
//
// Demonstrates how to convert each page of a PDF document into separate JPEG files using
// Aspose.Pdf's JpegDevice with default resolution and quality.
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
        const string outputFolder = "JpegPages";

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
            // JpegDevice does NOT implement IDisposable – instantiate it once
            var jpegDevice = new JpegDevice(); // default resolution and quality

            // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
            for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
            {
                // Build the output JPEG file name
                string outputPath = Path.Combine(outputFolder, $"page_{pageNumber}.jpg");

                // Create a FileStream for the output image and let JpegDevice render the page
                using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    jpegDevice.Process(pdfDoc.Pages[pageNumber], outStream);
                }

                Console.WriteLine($"Saved page {pageNumber} as JPEG: {outputPath}");
            }
        }

        Console.WriteLine("PDF to JPEG conversion completed.");
    }
}
