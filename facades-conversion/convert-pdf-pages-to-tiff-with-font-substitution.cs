// Convert Selected PDF Pages to Multi-Page TIFF with Font Substitution
//
// Demonstrates loading a PDF using PdfConverter, setting a page range (1‑3), applying a font
// substitution rule, and converting the selected pages into a single multi‑page TIFF image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;
using Aspose.Pdf.Devices; // Added for Resolution

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "TiffPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Add a font substitution rule: if a font is missing, use Arial instead
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("MissingFont", "Arial"));

        try
        {
            // PdfConverter implements IDisposable, so wrap it in a using block
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the source PDF file
                converter.BindPdf(inputPdf);

                // Set the page range to convert (pages 1 through 3)
                converter.StartPage = 1;
                converter.EndPage   = 3;

                // Optional: set resolution for the rasterized images
                converter.Resolution = new Resolution(150);

                // Perform the conversion preparation
                converter.DoConvert();

                // Save the selected pages as a TIFF file (single multi‑page TIFF)
                string outputPath = Path.Combine(outputDir, "Pages_1-3.tiff");
                converter.SaveAsTIFF(outputPath);
                Console.WriteLine($"Saved pages 1‑3 as TIFF: {outputPath}");

                // Release any resources held by the converter
                converter.Close();
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF to TIFF conversion: {ex.Message}");
        }
    }
}