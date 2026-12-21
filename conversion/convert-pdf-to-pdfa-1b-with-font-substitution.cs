// Convert PDF to PDF/A-1b with Font Substitution
//
// Demonstrates registering a simple font substitution for missing fonts, converting a PDF to
// PDF/A‑1b format, and saving the resulting file using Aspose.Pdf.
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
        const string outputPath = "output_pdfa1b.pdf";
        const string logPath = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Register a simple font substitution for any missing font.
        // "*" matches any missing font name, and "Arial" (or any installed font) is used as the fallback.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Convert the document to PDF/A‑1b. Pages that cannot be converted are removed.
                doc.Convert(logPath, PdfFormat.PDF_A_1B, ConvertErrorAction.Delete);

                // Save the resulting PDF/A‑1b file.
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/A-1b file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
