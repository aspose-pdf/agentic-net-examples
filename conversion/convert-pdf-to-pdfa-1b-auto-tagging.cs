// Convert PDF to PDF/A-1b with Auto‑Tagging
//
// Demonstrates how to enable global auto‑tagging, convert a PDF document to PDF/A‑1b format, and
// save the resulting file while logging conversion issues.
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

        // Enable global auto‑tagging for the upcoming conversion
        AutoTaggingSettings.Default.EnableAutoTagging = true;

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Convert the document to PDF/A‑1b; conversion issues are written to the log file
                doc.Convert(logPath, PdfFormat.PDF_A_1B, ConvertErrorAction.Delete);

                // Save the resulting PDF/A document
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/A‑1b file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}