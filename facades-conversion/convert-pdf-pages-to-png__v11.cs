// Convert PDF Pages to PNG with Custom Font
//
// Demonstrates loading a PDF, registering a custom TrueType font, configuring PdfConverter to
// convert pages 2‑5 at 150 DPI, and saving each page as a PNG image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution
using Aspose.Pdf.Text;   // for FontRepository, SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string pdfPath        = "input.pdf";
        const string outputFolder   = "PngPages";
        const string customFontPath = "customfont.ttf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        if (!File.Exists(customFontPath))
        {
            Console.Error.WriteLine($"Font not found: {customFontPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // Load the PDF document
        Document pdfDocument = new Document(pdfPath);

        // Register the custom TrueType font so that the converter can use it.
        // In recent Aspose.PDF versions the AddFont method was removed; use a substitution instead.
        // The first argument is the font name that may appear in the PDF (use the file name without extension).
        string fontName = Path.GetFileNameWithoutExtension(customFontPath);
        FontRepository.Substitutions.Add(new SimpleFontSubstitution(fontName, customFontPath));

        // Configure the PdfConverter
        using (PdfConverter converter = new PdfConverter())
        {
            converter.BindPdf(pdfDocument);
            converter.StartPage = 2;               // 1‑based page index
            converter.EndPage   = 5;
            converter.Resolution = new Resolution(150); // DPI

            // Prepare the conversion
            converter.DoConvert();

            // Export each page in the selected range as a PNG file
            for (int page = converter.StartPage; page <= converter.EndPage; page++)
            {
                string outPath = Path.Combine(outputFolder, $"Page_{page}.png");
                // GetNextImage infers the format from the file extension
                converter.GetNextImage(outPath);
                Console.WriteLine($"Saved page {page} as PNG → {outPath}");
            }

            // Release resources held by the converter
            converter.Close();
        }
    }
}
