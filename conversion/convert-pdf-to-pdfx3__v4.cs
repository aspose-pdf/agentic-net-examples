// Convert PDF to PDF/X-3 Format
//
// Loads a PDF file, converts it to the PDF/X-3 standard using PdfFormatConversionOptions, and saves
// the converted file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_pdfx3.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Configure conversion to PDF/X-3
                PdfFormatConversionOptions conversionOptions = new PdfFormatConversionOptions(PdfFormat.PDF_X_3)
                {
                    OptimizeFileSize = true
                    // PuaSymbolsProcessingStrategy can be set here if needed
                };

                // Convert the document
                doc.Convert(conversionOptions);

                // Save the converted PDF/X-3 file
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/X-3 file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}