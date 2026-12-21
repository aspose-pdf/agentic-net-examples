// Validate and Convert PDF to PDF/A-1b with Auto-Tagging
//
// The example loads a PDF, validates it against a PDF/A‑1b XML schema, enables auto‑tagging for
// accessibility, converts the document to PDF/A‑1b while logging errors, and saves the result.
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
        const string inputPdf = "input.pdf";
        const string validationXml = "validation.xml";
        const string logFile = "conversion_log.xml";
        const string outputPdf = "output_pdfa.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(validationXml))
        {
            Console.Error.WriteLine($"Validation XML not found: {validationXml}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPdf))
            {
                // Validate the PDF against the provided XML schema and PDF/A‑1b conformance
                bool isValid = doc.Validate(validationXml, PdfFormat.PDF_A_1B);
                Console.WriteLine($"Validation result: {(isValid ? "Valid" : "Invalid")}");

                // Enable auto‑tagging for accessibility
                AutoTaggingSettings.Default.EnableAutoTagging = true;

                // Convert to PDF/A‑1b using the overload that accepts a log file and error‑handling action
                doc.Convert(logFile, PdfFormat.PDF_A_1B, ConvertErrorAction.Delete);

                // Save the PDF/A‑1b document
                doc.Save(outputPdf);
            }

            Console.WriteLine($"PDF/A‑1b file saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
