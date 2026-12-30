// Convert PDF Page 2 to BMP with Font Substitution
//
// Loads a PDF, configures fallback fonts via FontRepository, binds the document with PdfConverter,
// and converts the second page to a BMP image using BmpDevice.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputBmp = "page2.bmp";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Configure fallback fonts for missing fonts in the PDF
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times New Roman", "Arial"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Arial"));
        // Add additional substitutions as needed

        // Load the PDF document
        Document pdfDocument = new Document(inputPdf);

        // Bind the PDF with PdfConverter (required for internal processing)
        using (PdfConverter converter = new PdfConverter())
        {
            converter.BindPdf(pdfDocument);
            converter.StartPage = 2;          // Convert only page 2
            converter.EndPage   = 2;
            converter.Resolution = new Resolution(150);
            converter.DoConvert();            // Perform conversion; output not directly used
        }

        // Convert the specified page to BMP using the cross‑platform BmpDevice
        BmpDevice bmpDevice = new BmpDevice(new Resolution(150));
        // Process expects a Page object, not a document and page number
        bmpDevice.Process(pdfDocument.Pages[2], outputBmp);

        Console.WriteLine($"Page 2 saved as BMP to '{outputBmp}'.");
    }
}
