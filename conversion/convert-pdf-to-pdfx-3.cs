// Convert PDF to PDF/X-3 with Aspose.Pdf
//
// Demonstrates loading a PDF document, configuring PDF/X‑3 conversion options, converting the
// document to PDF/X, and saving the result using Aspose.Pdf for .NET.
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
        const string outputPath = "output_pdfx.pdf";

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
                // Configure conversion options for PDF/X‑3
                PdfFormatConversionOptions options = new PdfFormatConversionOptions(PdfFormat.PDF_X_3)
                {
                    // Optional: reduce file size during conversion
                    OptimizeFileSize = true
                    // Note: PuaSymbolsProcessingStrategy can be set here if needed
                };

                // Perform the conversion to PDF/X using the options
                doc.Convert(options);

                // Save the converted PDF/X document to the desired output path
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/X file successfully saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}