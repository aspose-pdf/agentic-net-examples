// Convert First PDF Page to BMP Image
//
// Demonstrates how to load a PDF with Aspose.Pdf, extract the first page, and render it as a BMP
// file using BmpDevice at a specified resolution.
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
        const string outputBmp = "page1.bmp";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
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

            // Retrieve the first page (Aspose.Pdf uses 1‑based page indexing)
            Page firstPage = pdfDoc.Pages[1];

            // Create a BmpDevice with a desired resolution (e.g., 300 DPI)
            BmpDevice bmpDevice = new BmpDevice(new Resolution(300));

            // Render the first page into the BMP file (device does not need a using block)
            bmpDevice.Process(firstPage, outputBmp);
        }

        Console.WriteLine($"First page saved as BMP to '{outputBmp}'.");
    }
}
