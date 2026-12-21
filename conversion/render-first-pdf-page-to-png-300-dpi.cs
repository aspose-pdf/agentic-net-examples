// Render First PDF Page to PNG with 300 DPI
//
// Shows how to load a PDF using Aspose.Pdf, configure a PngDevice at 300 DPI, and render the first
// page to a PNG file.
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
        const string outputPath = "page1.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document contains at least one page
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF contains no pages.");
                return;
            }

            // PngDevice does NOT implement IDisposable, so do NOT wrap it in a using statement.
            // Set the desired DPI via the constructor and optionally enable a transparent background.
            var pngDevice = new PngDevice(new Resolution(300))
            {
                TransparentBackground = true
            };

            // Render the first page (index 1) to the specified PNG file
            pngDevice.Process(doc.Pages[1], outputPath);
        }

        Console.WriteLine($"First page rendered to PNG at '{outputPath}'.");
    }
}
