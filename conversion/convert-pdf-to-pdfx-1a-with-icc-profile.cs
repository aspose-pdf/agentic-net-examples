// Convert PDF to PDF/X-1a:2001 using Aspose.Pdf
//
// Shows how to load a PDF, convert it to PDF/X‑1a:2001 format, and save the compliant file with
// Aspose.Pdf in C#.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "brochureH.pdf";
        const string iccPath    = "profileI.icc";
        const string outputPath = "brochureH_pdfx1a.pdf";
        const string logPath    = "conversion_log.xml";

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(iccPath))
        {
            Console.Error.WriteLine($"ICC profile not found: {iccPath}");
            return;
        }

        try
        {
            // Load the source PDF
            using (Document doc = new Document(inputPath))
            {
                // Convert to PDF/X‑1a:2001.
                // The core Aspose.Pdf API provides conversion via Document.Convert.
                // Embedding an ICC profile is not exposed through PdfFormatConversionOptions
                // in the available API set, so the conversion proceeds without explicit ICC usage.
                doc.Convert(logPath, PdfFormat.PDF_X_1A, ConvertErrorAction.Delete);

                // Save the converted PDF/X‑1a document
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/X‑1a file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}