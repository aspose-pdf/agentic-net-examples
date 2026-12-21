// Convert PDF Pages to PNG Images
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page, and render the pages to PNG
// files using PngDevice at the default resolution.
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
        const string inputPath = "input.pdf";
        const string outputFolder = "OutputImages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // PngDevice does NOT implement IDisposable, so instantiate it without a using block
                PngDevice pngDevice = new PngDevice(); // default resolution

                // Aspose.Pdf uses 1‑based page indexing
                for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
                {
                    Page page = pdfDoc.Pages[pageNumber];
                    string outPath = Path.Combine(outputFolder, $"page_{pageNumber}.png");

                    // Dispose only the stream, not the device
                    using (FileStream imageStream = new FileStream(outPath, FileMode.Create))
                    {
                        pngDevice.Process(page, imageStream);
                    }
                }
            }

            Console.WriteLine($"PDF pages converted to PNG in folder: {outputFolder}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
