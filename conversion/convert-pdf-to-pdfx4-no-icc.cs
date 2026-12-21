// Convert PDF to PDF/X-4 without ICC Profile
//
// Demonstrates loading a PDF with Aspose.Pdf, converting it to PDF/X‑4 compliance using the default
// ICC profile, and saving the resulting file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input1.pdf";
        const string outputPath = "output_pdfx4.pdf";
        const string logPath    = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Convert the document to PDF/X‑4 compliance.
                // No external ICC profile is supplied; Aspose.Pdf uses the default profile.
                doc.Convert(logPath, PdfFormat.PDF_X_4, ConvertErrorAction.Delete);

                // Save the converted PDF/X‑4 file.
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/X‑4 file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}