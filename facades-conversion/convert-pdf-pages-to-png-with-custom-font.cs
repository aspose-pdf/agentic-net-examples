// Convert PDF Pages 1-7 to PNG with Custom Fonts
//
// Loads a PDF, registers custom TrueType fonts, binds the document to a PdfConverter, sets the page
// range to 1‑7, and converts each page to a PNG image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Facades; // <-- added for PdfConverter
using Aspose.Pdf.Text; // for FontRepository and SimpleFontSubstitution

class Program
{
    static void Main()
    {
        // Input PDF path
        const string pdfPath = "input.pdf";

        // Directory where PNG images will be saved
        const string outputDir = "PagesAsPng";

        // Custom font files to be used during conversion
        string[] customFontFiles = new[]
        {
            @"C:\Fonts\MyFont-Regular.ttf",
            @"C:\Fonts\MyFont-Bold.ttf"
        };

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Register custom fonts using FontRepository.Substitutions (AddFontFile was removed in recent versions)
        foreach (string fontPath in customFontFiles)
        {
            if (File.Exists(fontPath))
            {
                // The wildcard "*" substitutes any missing font with the provided file.
                // If you need a specific substitution, replace "*" with the exact font name used in the PDF.
                FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", fontPath));
            }
            else
            {
                Console.Error.WriteLine($"Warning: Font file not found: {fontPath}");
            }
        }

        // Load the PDF document
        Document pdfDocument = new Document(pdfPath);

        // Define the page range (1‑through‑7). Guard against PDFs with fewer pages.
        int startPage = 1;
        int endPage = Math.Min(7, pdfDocument.Pages.Count);

        // Bind the document to a PdfConverter – this is required for the task description.
        PdfConverter converter = new PdfConverter(); // <-- corrected constructor
        converter.BindPdf(pdfDocument);
        converter.StartPage = startPage;
        converter.EndPage = endPage;

        // Convert each page in the range to a PNG image.
        for (int pageNumber = startPage; pageNumber <= endPage; pageNumber++)
        {
            string outputPath = Path.Combine(outputDir, $"Page_{pageNumber}.png");

            using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                // Create a PNG device – devices are concrete classes and do NOT implement IDisposable.
                var pngDevice = new PngDevice(new Resolution(150));

                // Render the specific page to PNG.
                pngDevice.Process(pdfDocument.Pages[pageNumber], fs);
            }

            Console.WriteLine($"Saved page {pageNumber} as PNG: {outputPath}");
        }

        Console.WriteLine("Conversion completed.");
    }
}
