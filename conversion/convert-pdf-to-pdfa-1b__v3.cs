// Convert PDF to PDF/A-1b with Error Handling
//
// Demonstrates converting a PDF to PDF/A‑1b using Aspose.Pdf, setting a generic font substitution,
// handling conversion errors, and saving the output.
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

        // Register a generic font substitution to avoid missing‑font errors during conversion
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

        // Load the source PDF
        using (Document doc = new Document(inputPath))
        {
            // Convert to PDF/A‑1b using the overload that accepts a log file and error‑handling action.
            // ConvertErrorAction.Skip does not exist in older versions; Delete is the closest fallback.
            doc.Convert(logPath, PdfFormat.PDF_A_1B, ConvertErrorAction.Delete);

            // Save the converted PDF/A‑1b document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF converted to PDF/A-1b and saved as '{outputPath}'.");
    }
}
