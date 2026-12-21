// Convert First PDF Page to GIF
//
// Shows how to load a PDF with Aspose.Pdf, verify it contains pages, and use GifDevice to render
// the first page as a GIF image.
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
        const string outputGif = "output.gif";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Verify that the document has at least one page (pages are 1‑based)
            if (pdfDoc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF contains no pages.");
                return;
            }

            // GifDevice does NOT implement IDisposable, so do NOT wrap it in a using statement
            GifDevice gifDevice = new GifDevice(); // default resolution (96 DPI) – adjust if needed

            // Convert the first page (index 1) to a GIF image and save directly to a file
            gifDevice.Process(pdfDoc.Pages[1], outputGif);
        }

        Console.WriteLine($"First page saved as GIF: {outputGif}");
    }
}
