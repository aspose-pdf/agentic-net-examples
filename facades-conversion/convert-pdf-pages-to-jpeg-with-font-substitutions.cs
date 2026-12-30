// Convert PDF Pages to JPEG with Font Substitutions
//
// The example loads a PDF, registers font substitution rules via FontRepository, and converts the
// first three pages to JPEG images using JpegDevice.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Register font substitutions – use SimpleFontSubstitution (the correct type)
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", "Helvetica"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times New Roman", "Times-Roman"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Courier New", "Courier"));

        // Load the PDF document
        Document pdfDocument = new Document(pdfPath);

        // Convert pages 1‑3 to JPEG images using JpegDevice
        // JpegDevice constructor: (resolution DPI, quality 0‑100)
        JpegDevice jpegDevice = new JpegDevice(150, 90);

        int maxPage = Math.Min(3, pdfDocument.Pages.Count);
        for (int pageNumber = 1; pageNumber <= maxPage; pageNumber++)
        {
            string outPath = $"page_{pageNumber}.jpg";
            using (FileStream outStream = new FileStream(outPath, FileMode.Create))
            {
                // Process the specific page of the document
                jpegDevice.Process(pdfDocument.Pages[pageNumber], outStream);
            }
            Console.WriteLine($"Saved page {pageNumber} as {outPath}");
        }
    }
}
