// Convert Middle PDF Page to JPEG (200 DPI)
//
// Loads a PDF, selects its middle page, and renders that page to a JPEG image at 200 DPI using
// Aspose.Pdf.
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
        const string outputJpegPath = "middle_page.jpg";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            int pageCount = pdfDoc.Pages.Count;
            if (pageCount == 0)
            {
                Console.Error.WriteLine("The PDF contains no pages.");
                return;
            }

            // Compute the middle page (for even counts we take the lower middle).
            int middlePageNumber = (pageCount + 1) / 2; // 1‑based index

            // Create a JPEG device with the desired resolution (200 DPI).
            // Devices are not IDisposable, so do NOT wrap them in a using statement.
            JpegDevice jpegDevice = new JpegDevice(new Resolution(200));

            // Render the selected page to a file stream.
            using (FileStream outStream = new FileStream(outputJpegPath, FileMode.Create, FileAccess.Write))
            {
                jpegDevice.Process(pdfDoc.Pages[middlePageNumber], outStream);
            }
        }

        Console.WriteLine($"Middle page saved as JPEG to '{outputJpegPath}'.");
    }
}
