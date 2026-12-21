// Convert PDF to PDF/A-1b with Font Substitution and Auto‑Tagging
//
// Shows how to load a PDF, register a global SimpleFontSubstitution, enable auto‑tagging for
// accessibility, convert the document to PDF/A‑1b, and save the resulting file.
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
        const string outputPath = "output_pdfa.pdf";
        const string logPath = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Register a global font substitution: any missing font will be replaced with Arial.
        // The wildcard "*" matches all fonts that are not available.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

        // Load the PDF document.
        using (Document doc = new Document(inputPath))
        {
            // Enable auto‑tagging for accessibility.
            AutoTaggingSettings.Default.EnableAutoTagging = true;

            // Convert the document to PDF/A‑1b. A conversion log is written to logPath.
            doc.Convert(logPath, PdfFormat.PDF_A_1B, ConvertErrorAction.Delete);

            // Save the PDF/A‑1b compliant file.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A-1b file saved to '{outputPath}'.");
    }
}
