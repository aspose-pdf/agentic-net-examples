// Convert PDF Page to GIF at 200 DPI
//
// Shows how to load a PDF with Aspose.Pdf, verify the fourth page exists, and convert that page to
// a GIF image at 200 DPI, saving the result to a file.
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
        const string pdfPath = "input.pdf";
        const string gifPath = "page4.gif";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document; Aspose.Pdf uses 1‑based page indexing.
        using (Document pdfDoc = new Document(pdfPath))
        {
            if (pdfDoc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The PDF does not contain a fourth page.");
                return;
            }

            // Create a GIF device with a resolution of 200 DPI.
            // Image devices (GifDevice, PngDevice, JpegDevice, etc.) do NOT implement IDisposable.
            GifDevice gifDevice = new GifDevice(new Resolution(200));

            // Convert page 4 to GIF and write the result to a file.
            using (FileStream outStream = new FileStream(gifPath, FileMode.Create, FileAccess.Write))
            {
                gifDevice.Process(pdfDoc.Pages[4], outStream);
            }
        }

        Console.WriteLine($"Page 4 has been saved as GIF to '{gifPath}'.");
    }
}
