// Convert PDF Pages 5‑6 to High‑Quality TIFF with Custom Font Mapping
//
// Demonstrates loading a PDF with Aspose.Pdf.Facades.PdfConverter, registering a custom font for
// substitution, setting a 300 DPI resolution, and converting pages 5‑6 to separate TIFF images.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution
using Aspose.Pdf.Text;   // required for FontRepository and SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string customFont = "customfont.ttf";
        const string outputFolder = "TiffPages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        if (!File.Exists(customFont))
        {
            Console.Error.WriteLine($"Font file not found: {customFont}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // Register the custom font for substitution (FontRepository.AddFontFile was removed in newer versions).
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", customFont));

        // Create a PdfConverter instance.
        using (PdfConverter converter = new PdfConverter())
        {
            // Load the source PDF.
            converter.BindPdf(pdfPath);

            // Define the page range we want to convert (pages 5‑6).
            converter.StartPage = 5;
            converter.EndPage   = 6;

            // Set rasterization resolution to 300 DPI for high‑quality output.
            converter.Resolution = new Resolution(300);

            // Prepare the conversion.
            converter.DoConvert();

            // Convert each page to a separate TIFF file.
            for (int pageNumber = converter.StartPage; pageNumber <= converter.EndPage; pageNumber++)
            {
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.tiff");
                // GetNextImage infers the format from the file extension.
                converter.GetNextImage(outputPath);
                Console.WriteLine($"Page {pageNumber} saved as TIFF: {outputPath}");
            }

            // Release resources.
            converter.Close();
        }
    }
}
