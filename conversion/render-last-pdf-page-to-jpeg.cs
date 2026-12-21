// Render Last PDF Page to JPEG at 600 DPI
//
// Loads a PDF document, extracts its last page, and renders that page to a JPEG image at 600 DPI
// using Aspose.Pdf's JpegDevice.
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
        const string outputPath = "last_page.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; get the last page number
            int lastPageNumber = pdfDoc.Pages.Count;
            Page lastPage = pdfDoc.Pages[lastPageNumber];

            // Create a JPEG rendering device with 600 DPI resolution
            JpegDevice jpegDevice = new JpegDevice(600);

            // Render the last page to a JPEG file
            jpegDevice.Process(lastPage, outputPath);
        }

        Console.WriteLine($"Last page rendered to JPEG: {outputPath}");
    }
}