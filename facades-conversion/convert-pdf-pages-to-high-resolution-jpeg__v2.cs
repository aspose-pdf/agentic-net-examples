// Convert PDF Pages to High-Resolution JPEG with Font Substitution
//
// Loads a PDF, configures a font substitution, sets a 300 DPI resolution, and converts the first
// two pages to JPEG images using the PdfConverter facade.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;               // Font substitution classes
using Aspose.Pdf.Devices;            // Resolution struct

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputFolder);

        // Configure font substitution: if "Times New Roman" is missing, use "Arial".
        // SimpleFontSubstitution takes the source font name and the substitute font name.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times New Roman", "Arial"));

        // Load the PDF document.
        Document pdfDoc = new Document(inputPdf);

        // Initialise the PdfConverter facade.
        PdfConverter converter = new PdfConverter();
        converter.BindPdf(pdfDoc);

        // Convert only pages 1 and 2.
        converter.StartPage = 1;
        converter.EndPage   = Math.Min(2, pdfDoc.Pages.Count);

        // Set a high resolution (300 DPI) for rasterisation.
        converter.Resolution = new Resolution(300);

        // Perform the conversion.
        converter.DoConvert();

        // Save each converted page as a high‑quality JPEG.
        for (int page = converter.StartPage; page <= converter.EndPage; page++)
        {
            string outPath = Path.Combine(outputFolder, $"Page_{page}.jpg");
            // GetNextImage infers the image format from the file extension.
            converter.GetNextImage(outPath);
            Console.WriteLine($"Saved page {page} as JPEG to '{outPath}'.");
        }

        // Release resources held by the converter.
        converter.Close();
    }
}
