// Convert PDF Pages to GIF Images
//
// Demonstrates how to load a PDF with Aspose.Pdf, iterate through its pages, and save each page as
// a separate GIF image using GifDevice at 100 DPI.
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
        const string outputFolder = "GifPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // GifDevice expects a Resolution object, not an int, and it does not implement IDisposable.
            var gifDevice = new GifDevice(new Resolution(100));

            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= pdfDoc.Pages.Count; i++)
            {
                string outPath = Path.Combine(outputFolder, $"page_{i}.gif");

                // Write the GIF image for the current page to a file stream
                using (FileStream outStream = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    gifDevice.Process(pdfDoc.Pages[i], outStream);
                }
            }
        }

        Console.WriteLine($"PDF pages have been converted to GIF images in '{outputFolder}'.");
    }
}
