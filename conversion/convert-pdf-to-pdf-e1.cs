// Convert PDF to PDF/E-1 Format
//
// Demonstrates loading a PDF with Aspose.Pdf, converting it to PDF/E‑1 format, and saving the
// resulting file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "brochureG.pdf";
        const string outputPath = "brochureG_PDFE1.pdf";

        // Verify the source file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Convert the document to PDF/E‑1 format.
                // The simple overload writes a conversion log and performs the conversion.
                string logFile = "conversion_log.xml";
                doc.Convert(logFile, PdfFormat.PDF_E_1, ConvertErrorAction.Delete);

                // Save the converted document.
                doc.Save(outputPath);
            }

            Console.WriteLine($"Conversion complete. PDF/E‑1 saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}