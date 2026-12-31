// Convert PDF Pages to JPEG Images with Sequential Filenames
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating through each page, and converting each page
// to a JPEG file saved with a two‑digit sequential suffix (01, 02, …).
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
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "Images";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document
        using (Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document(inputPdfPath))
        {
            // Iterate over all pages (1‑based indexing)
            for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
            {
                // Build output file name with a two‑digit sequential suffix (01, 02, …)
                string outputFileName = $"page_{pageNumber:D2}.jpg";
                string outputPath = Path.Combine(outputFolder, outputFileName);

                // Configure JPEG device (resolution can be adjusted as needed)
                Aspose.Pdf.Devices.JpegDevice jpegDevice = new Aspose.Pdf.Devices.JpegDevice(
                    new Aspose.Pdf.Devices.Resolution(300));

                // Convert the specific page to JPEG and save
                jpegDevice.Process(pdfDoc.Pages[pageNumber], outputPath);

                Console.WriteLine($"Saved page {pageNumber} as {outputFileName}");
            }
        }

        Console.WriteLine("Conversion completed.");
    }
}