// Convert First PDF Page to JPEG
//
// Shows how to load a PDF with Aspose.Pdf, create a JpegDevice with a specific resolution and
// quality, and convert the first page of the document to a JPEG image.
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
        const string outputJpeg = "page1.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Verify that the document has at least one page
            if (pdfDoc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF contains no pages.");
                return;
            }

            // Create a JPEG device with 300 DPI and quality 90.
            // JpegDevice constructor expects a Resolution object and a quality value (0‑100).
            var resolution = new Resolution(300);
            JpegDevice jpegDevice = new JpegDevice(resolution, 90);

            // Convert the first page to JPEG and save to the specified file
            jpegDevice.Process(pdfDoc.Pages[1], outputJpeg);
        }

        Console.WriteLine($"First page saved as JPEG to '{outputJpeg}'.");
    }
}