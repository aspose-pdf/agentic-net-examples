// Convert PDF to PDF/X-1a:2001 Compliance
//
// Demonstrates loading a PDF with Aspose.Pdf, converting it to PDF/X‑1a:2001 using the default
// output‑intent profile, and saving the compliant file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input3.pdf";
        const string outputPath = "output_pdfx1a.pdf";
        const string logPath    = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF
            using (Document doc = new Document(inputPath))
            {
                // Convert to PDF/X-1a:2001 using the default output‑intent profile.
                // The Convert method writes a conversion log; the log file path is required.
                doc.Convert(logPath, PdfFormat.PDF_X_1A_2001, ConvertErrorAction.Delete);

                // Save the converted PDF/X‑1a compliant document.
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/X‑1a:2001 compliant file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}