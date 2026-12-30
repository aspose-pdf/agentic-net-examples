// Convert PDF Pages to BMP Images with Font Substitution
//
// Loads a PDF, configures font substitution, sets a page range and resolution, and converts the
// selected pages to BMP images using PdfConverter and BmpDevice.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;
using Aspose.Pdf.Devices; // for Resolution and BmpDevice

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputDir = "BmpPages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Font substitution: replace missing "Times New Roman" with "Arial"
        FontRepository.Substitutions.Add(
            new SimpleFontSubstitution("Times New Roman", "Arial"));

        // Load the PDF document (needed for page access when rendering BMPs)
        var pdfDocument = new Document(pdfPath);

        // PdfConverter for preparing conversion (required for page range & resolution settings)
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the PDF document
            converter.BindPdf(pdfDocument);

            // Set conversion range and resolution
            converter.StartPage = 1;
            converter.EndPage = 4;
            converter.Resolution = new Resolution(300);

            // Perform the conversion preparation step
            converter.DoConvert();

            // Create a BMP device (devices are not IDisposable, so no using block)
            var bmpDevice = new BmpDevice(new Resolution(300));

            // Render each selected page to a BMP image using BmpDevice
            for (int pageNum = converter.StartPage; pageNum <= converter.EndPage; pageNum++)
            {
                string outPath = Path.Combine(outputDir, $"page_{pageNum}.bmp");
                bmpDevice.Process(pdfDocument.Pages[pageNum], outPath);
            }
        }

        Console.WriteLine($"BMP images saved to '{outputDir}'.");
    }
}
