// Convert First PDF Page to PNG
//
// Shows how to load a PDF with Aspose.Pdf, verify it has pages, and render the first page as a PNG
// image using PngDevice.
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
        const string outputPng = "page1.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Verify that the document contains at least one page
            if (pdfDoc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF does not contain any pages.");
                return;
            }

            // PngDevice does NOT implement IDisposable, so do NOT wrap it in a using statement.
            // You can optionally specify a resolution, e.g., new PngDevice(new Resolution(300)).
            var pngDevice = new PngDevice();
            pngDevice.Process(pdfDoc.Pages[1], outputPng);
        }

        Console.WriteLine($"First page saved as PNG to '{outputPng}'.");
    }
}
