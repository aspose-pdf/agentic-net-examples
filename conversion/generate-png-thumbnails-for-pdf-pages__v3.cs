// Generate PNG Thumbnails for PDF Pages
//
// Creates 90 × 130 PNG thumbnails for each page of a PDF document and saves them to a local folder.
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
            // Create a concrete PNG device (devices are not IDisposable, so no using block)
            var pngDevice = new PngDevice(90, 130);

            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
            {
                // Build the output file name
                string outputPath = Path.Combine(outputFolder, $"thumb_page_{pageNumber}.png");

                // Save each page as a PNG thumbnail using the device's Process method
                using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
                {
                    pngDevice.Process(pdfDoc.Pages[pageNumber], imageStream);
                }

                Console.WriteLine($"Thumbnail saved: {outputPath}");
            }
        }

        Console.WriteLine("All thumbnails generated successfully.");
    }
}
