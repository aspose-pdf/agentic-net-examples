// Convert PDF to PDF/A‑3b with Auto‑Tagging and Font Substitution
//
// The example loads a PDF, enables global auto‑tagging, registers a fallback font substitution,
// converts the document to PDF/A‑3b format while generating a conversion log, and saves the
// resulting file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output_pdfa3b.pdf";
        const string logPath = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Enable auto‑tagging globally
        AutoTaggingSettings.Default.EnableAutoTagging = true;

        // Register a simple font substitution that will be used for any missing font.
        // "*" means any font that cannot be found will be replaced with the specified fallback (e.g., Arial).
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

        using (Document doc = new Document(inputPath))
        {
            // Convert to PDF/A‑3b. The conversion log will be written to logPath.
            doc.Convert(logPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Save the resulting PDF/A‑3b file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑3b saved to '{outputPath}'.");
    }
}
