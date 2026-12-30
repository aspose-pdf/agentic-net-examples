// Convert PDF Pages to GIF with Custom Font Mapping
//
// Shows how to load a PDF with PdfConverter, add custom font substitutions, set a 180 DPI
// resolution, and convert each page to separate GIF images.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text; // required for FontRepository and SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";
        const string outputDir = "GifPages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Register custom fonts – PdfConverter will use the fonts that are loaded into the FontRepository
        // In recent Aspose.PDF versions AddFont was removed; use Substitutions with SimpleFontSubstitution.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("CustomFont1", @"C:\Fonts\CustomFont1.ttf"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("CustomFont2", @"C:\Fonts\CustomFont2.otf"));
        // If you also need to map PDF‑internal font names to the above fonts, add additional substitutions as required.

        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF file
            converter.BindPdf(pdfPath);

            // Set the page range – convert the whole document
            converter.StartPage = 1;
            converter.EndPage   = converter.PageCount; // PageCount is 1‑based after BindPdf

            // Set the rendering resolution (DPI)
            converter.Resolution = new Resolution(180);

            // Prepare the conversion
            converter.DoConvert();

            // Convert each page to a GIF image using GetNextImage (format inferred from file extension)
            for (int i = 1; i <= converter.PageCount; i++)
            {
                string outPath = Path.Combine(outputDir, $"page_{i}.gif");
                converter.GetNextImage(outPath); // saves the current page as GIF
                Console.WriteLine($"Saved page {i} as GIF: {outPath}");
            }
        }
    }
}
