// Validate and Convert PDF to PDF/A‑3b with Font Substitution
//
// The example loads a PDF, validates it against PDF/A‑1b, applies a simple font substitution for
// missing fonts, converts the document to PDF/A‑3b while handling errors, and saves the result.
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
        const string conversionLogPath = "conversion_log.xml";
        const string validationLogPath = "validation_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF
        using (Document doc = new Document(inputPath))
        {
            // Validate the PDF (returns a bool)
            bool isValid = doc.Validate(validationLogPath, PdfFormat.PDF_A_1B);
            Console.WriteLine($"Validation completed. IsValid: {isValid}");

            // Apply simple font substitution for missing fonts
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

            // Convert to PDF/A‑3b, skipping problematic elements by deleting them
            doc.Convert(conversionLogPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Save the resulting PDF/A‑3b document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑3b file saved to '{outputPath}'.");
    }
}