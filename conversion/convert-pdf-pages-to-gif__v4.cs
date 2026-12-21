// Convert PDF Pages to GIF Images
//
// Loads a PDF file, iterates through each page, and saves each page as an individual GIF image
// using Aspose.Pdf's GifDevice with default settings.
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
        const string outputFolder = "GifPages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
            {
                // Build the output file name (e.g., Page_1.gif, Page_2.gif, ...)
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.gif");

                // Create a GIF device with default settings
                GifDevice gifDevice = new GifDevice();

                // Convert the current page to GIF and write directly to a file stream
                using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
                {
                    gifDevice.Process(pdfDoc.Pages[pageNumber], imageStream);
                }

                Console.WriteLine($"Saved page {pageNumber} as GIF to '{outputPath}'.");
            }
        }

        Console.WriteLine("All pages have been converted to GIF images.");
    }
}