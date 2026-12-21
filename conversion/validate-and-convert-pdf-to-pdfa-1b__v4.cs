// Validate PDF and Convert to PDF/A‑1b with Font Substitution
//
// The example loads a PDF, registers a fallback font, validates the document, converts it to
// PDF/A‑1b while skipping problematic objects, and saves the result.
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
        const string validationReport = "validation_report.xml";
        const string conversionLog = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Register a fallback font for any missing fonts
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

        using (Document doc = new Document(inputPath))
        {
            // Validate the document (writes an XML report). The overload requires an output file and a format.
            bool isValid = doc.Validate(validationReport, PdfFormat.PDF_UA_1);
            Console.WriteLine($"Validation result: {(isValid ? "conformant" : "non‑conformant")}, report saved to {validationReport}");

            // Convert to PDF/A‑1b. Use the overload that accepts a log file, target format and error‑handling action.
            // ConvertErrorAction.Skip does not exist in older versions; Delete is universally available and skips problematic objects.
            doc.Convert(conversionLog, PdfFormat.PDF_A_1B, ConvertErrorAction.Delete);

            // Save the converted PDF/A‑1b file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑1b saved to '{outputPath}'.");
    }
}
