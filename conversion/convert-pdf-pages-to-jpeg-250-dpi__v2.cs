// Convert PDF Pages to JPEG Images at 250 DPI
//
// Demonstrates loading a PDF with Aspose.Pdf, converting the first five pages to JPEG images at 250
// DPI, and saving each image to a folder.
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
        const string outputFolder = "Images";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Pages are 1‑based; iterate from 1 to 5 (or up to the last page if fewer)
            int lastPage = Math.Min(5, pdfDoc.Pages.Count);
            for (int pageNumber = 1; pageNumber <= lastPage; pageNumber++)
            {
                // Create a JPEG device with 250 DPI resolution and maximum quality (100)
                JpegDevice jpegDevice = new JpegDevice(new Resolution(250), 100);

                // Build output file name
                string outputPath = Path.Combine(outputFolder, $"page_{pageNumber}.jpg");

                // Convert the page to JPEG and save directly to file
                jpegDevice.Process(pdfDoc.Pages[pageNumber], outputPath);

                Console.WriteLine($"Saved page {pageNumber} as JPEG to '{outputPath}'.");
            }
        }
    }
}