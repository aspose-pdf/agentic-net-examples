// Convert Last PDF Page to GIF
//
// Shows how to load a PDF, select its last page, and convert that page to a GIF image using
// Aspose.Pdf's default conversion settings.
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
        const string outputGifPath = "last_page.gif";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing. The last page index is Pages.Count.
            int lastPageIndex = pdfDoc.Pages.Count;

            // GifDevice is a concrete image device. It does NOT implement IDisposable, so do NOT wrap it in a using statement.
            GifDevice gifDevice = new GifDevice();

            // Create a file stream for the output GIF.
            using (FileStream gifStream = new FileStream(outputGifPath, FileMode.Create, FileAccess.Write))
            {
                // Convert the last page and write the result to the stream.
                // The correct method is Process(page, stream), not Save.
                gifDevice.Process(pdfDoc.Pages[lastPageIndex], gifStream);
            }
        }

        Console.WriteLine($"Last page saved as GIF to '{outputGifPath}'.");
    }
}
