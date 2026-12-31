// Convert PDF Page to BMP with Form Fields
//
// Loads a PDF, verifies that page 3 exists, and converts that page to a BMP image while rendering
// any form fields using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputBmp = "page3.bmp";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document. Form fields are rendered by default; no FormPresentationMode is required.
        Document pdfDocument = new Document(inputPdf);
        try
        {
            // Verify that page 3 exists (pages are 1‑based).
            if (pdfDocument.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document contains fewer than 3 pages.");
                return;
            }

            // Create a BMP device. Devices are concrete but do NOT implement IDisposable, so do NOT wrap them in a using block.
            var resolution = new Resolution(150); // 150 DPI – adjust as needed
            BmpDevice bmpDevice = new BmpDevice(resolution);

            // Convert only page 3 to BMP. Dispose only the stream (and the Document in the finally block).
            using (FileStream outStream = new FileStream(outputBmp, FileMode.Create, FileAccess.Write))
            {
                bmpDevice.Process(pdfDocument.Pages[3], outStream);
            }
        }
        finally
        {
            // Ensure the Document is disposed.
            pdfDocument.Dispose();
        }

        Console.WriteLine($"Page 3 has been converted to BMP and saved as '{outputBmp}'.");
    }
}
