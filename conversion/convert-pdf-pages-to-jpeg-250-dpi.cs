// Convert PDF Pages to JPEG Images
//
// Loads a PDF with Aspose.Pdf, selects a page range, and saves each page as a JPEG image at a
// specified DPI.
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
        const string outputFolder = "PagesAsJpeg";
        const int startPage = 2;
        const int endPage = 4;
        const int dpi = 250;

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDocument = new Document(inputPdfPath))
        {
            // Ensure the requested page range exists
            int maxPage = Math.Min(endPage, pdfDocument.Pages.Count);
            if (startPage > maxPage)
            {
                Console.Error.WriteLine("Requested start page exceeds the number of pages in the document.");
                return;
            }

            // Configure JPEG device with the desired DPI
            JpegDevice jpegDevice = new JpegDevice(new Resolution(dpi));

            // Process each page in the range [startPage, maxPage]
            for (int pageNumber = startPage; pageNumber <= maxPage; pageNumber++)
            {
                string outputPath = Path.Combine(outputFolder, $"page_{pageNumber}.jpg");

                // Save the page as a JPEG image
                using (FileStream imageStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    jpegDevice.Process(pdfDocument.Pages[pageNumber], imageStream);
                }

                Console.WriteLine($"Page {pageNumber} saved as JPEG to '{outputPath}'.");
            }
        }
    }
}