// Convert PDF to PDF/X-1a:2001
//
// Shows how to load a PDF with Aspose.Pdf, convert it to PDF/X‑1a:2001 compliance, and save the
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
        const string inputPath  = "manualM.pdf";
        const string outputPath = "manualM_pdfx1a.pdf";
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
                // Convert to PDF/X‑1a:2001 (PdfFormat.PDF_X_1A)
                // Errors are removed during conversion (ConvertErrorAction.Delete)
                doc.Convert(logPath, PdfFormat.PDF_X_1A, ConvertErrorAction.Delete);

                // Save the converted, compliant PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Conversion successful. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}