// Convert PDF to PDF/A‑1b
//
// Demonstrates loading a PDF with Aspose.Pdf, converting it to PDF/A‑1b using
// PdfFormatConversionOptions, and saving the resulting PDF/A file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_pdfa.pdf";
        const string logPath    = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Configure conversion to PDF/A‑1b; OptimizeFileSize is optional
                PdfFormatConversionOptions options = new PdfFormatConversionOptions(PdfFormat.PDF_A_1B)
                {
                    OptimizeFileSize = true
                    // If needed, set PuaSymbolsProcessingStrategy here
                };

                // Perform the conversion
                doc.Convert(options);

                // Save the resulting PDF/A document
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/A file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}