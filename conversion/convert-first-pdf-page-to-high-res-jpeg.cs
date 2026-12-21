// Convert First PDF Page to High-Resolution JPEG
//
// Demonstrates loading a PDF with Aspose.Pdf, creating a 300 DPI JpegDevice, and converting the
// first page to a high‑resolution JPEG file.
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
        const string jpegPath = "page1.jpg";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        using (Document pdfDoc = new Document(pdfPath))
        {
            // Verify that the document has at least one page
            if (pdfDoc.Pages.Count < 1)
            {
                Console.Error.WriteLine("PDF contains no pages.");
                return;
            }

            // Create a JPEG device with 300 DPI resolution
            JpegDevice jpegDevice = new JpegDevice(new Resolution(300));

            // Convert the first page (1‑based index) to JPEG and save
            using (FileStream imageStream = new FileStream(jpegPath, FileMode.Create, FileAccess.Write))
            {
                jpegDevice.Process(pdfDoc.Pages[1], imageStream);
            }

            Console.WriteLine($"First page saved as high‑resolution JPEG: {jpegPath}");
        }
    }
}