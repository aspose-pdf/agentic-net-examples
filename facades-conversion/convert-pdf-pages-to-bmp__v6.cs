// Convert PDF Pages to BMP Images
//
// Shows how to load a PDF with Aspose.Pdf, iterate through its pages, and convert each page to a
// separate BMP image file.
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
        const string outputDir = "BmpPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Define the resolution (DPI) for the output BMP images
            var resolution = new Resolution(150);

            // Loop through each page (Aspose.Pdf uses 1‑based indexing)
            for (int pageNumber = 1; pageNumber <= doc.Pages.Count; pageNumber++)
            {
                string outputPath = Path.Combine(outputDir, $"Page_{pageNumber}.bmp");

                // Create a BMP device and write the page to a file stream
                using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    var bmpDevice = new BmpDevice(resolution);
                    // Process expects a Page object and the output stream (2 arguments)
                    bmpDevice.Process(doc.Pages[pageNumber], fs);
                }

                Console.WriteLine($"Saved page {pageNumber} as BMP → {outputPath}");
            }
        }
    }
}
