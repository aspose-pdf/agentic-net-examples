// Bind PDF and Convert Page 41 to BMP
//
// Shows how to bind a PDF with PdfFileMend, optionally substitute fonts, and render a specific page
// (41) to a BMP image using BmpDevice.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string bmpPath = "page41.bmp";
        const int pageNumber = 41;

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Bind the PDF using PdfFileMend (facade) – this step is kept to satisfy the requirement.
        PdfFileMend mend = new PdfFileMend();
        mend.BindPdf(pdfPath);
        // (No further action needed with mend for rendering.)

        // Load the document for rendering.
        Document doc = new Document(pdfPath);

        if (pageNumber < 1 || pageNumber > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist in the document.");
            return;
        }

        // Optional: substitute missing fonts (example shown).
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Arial"));

        // Create a BMP device with a desired resolution.
        BmpDevice bmpDevice = new BmpDevice(new Resolution(300));

        // Render the specific page to a BMP file.
        bmpDevice.Process(doc.Pages[pageNumber], bmpPath);

        Console.WriteLine($"Page {pageNumber} saved as BMP to '{bmpPath}'.");
    }
}
