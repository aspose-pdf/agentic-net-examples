// Convert PDF to PDF/A‑4 with Font Substitution and Auto‑Tagging
//
// Loads a PDF, applies a simple font substitution for missing fonts, enables automatic tagging,
// converts the document to PDF/A‑4, and saves the result while logging conversion issues.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_pdfa4.pdf";
        const string logPath    = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Apply simple font substitution to replace missing fonts with a fallback font (e.g., Arial)
            // The wildcard "*" matches any missing font.
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

            // Enable automatic tagging of the document (global static settings)
            AutoTaggingSettings.Default.EnableAutoTagging = true;

            // Convert the document to PDF/A‑4 format; the log file records any conversion issues
            doc.Convert(logPath, PdfFormat.PDF_A_4, ConvertErrorAction.Delete);

            // Save the resulting PDF/A‑4 document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑4 file saved to '{outputPath}'.");
    }
}
