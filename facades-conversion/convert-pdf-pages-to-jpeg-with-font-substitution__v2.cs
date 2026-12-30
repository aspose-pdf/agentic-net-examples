// Convert PDF Pages to JPEG with Font Substitution
//
// Demonstrates loading a PDF, registering font substitutions, setting a page range and resolution,
// and converting the selected pages to JPEG images using PdfConverter.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution
using Aspose.Pdf.Text;   // for SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputFolder = "Images";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document (required for conversion)
        using var pdfDocument = new Document(pdfPath);

        // Register font substitutions via FontRepository (Document.FontSubstitutes no longer exists)
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", @"C:\Fonts\arial.ttf"));
        // Add more substitutions as required, e.g.:
        // FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times New Roman", @"C:\Fonts\times.ttf"));

        // Initialise PdfConverter and bind the document
        using var converter = new PdfConverter();
        converter.BindPdf(pdfDocument);

        // Set the page range and resolution (Resolution object, not an int)
        converter.StartPage = 3;               // start from page 3 (1‑based indexing)
        converter.EndPage   = 6;               // end at page 6
        converter.Resolution = new Resolution(72); // DPI

        // Prepare the conversion
        converter.DoConvert();

        // Convert each page in the specified range to JPEG images
        for (int page = converter.StartPage; page <= converter.EndPage; page++)
        {
            string outPath = Path.Combine(outputFolder, $"page_{page}.jpg");
            // GetNextImage infers the format from the file extension (".jpg" => JPEG)
            converter.GetNextImage(outPath);
            Console.WriteLine($"Saved page {page} as JPEG to '{outPath}'.");
        }
        // Resources are released automatically by the using statements
    }
}
