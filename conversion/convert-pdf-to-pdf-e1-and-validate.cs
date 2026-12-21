// Convert PDF to PDF/E-1 and Generate Validation Report
//
// The example loads a PDF file, converts it to PDF/E‑1 format using Aspose.Pdf's Document.Convert
// method, then validates the resulting file and creates an XML validation report.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "specificationU.pdf";
        const string outputPath = "specificationU_PDFE1.pdf";
        const string reportPath = "specificationU_validation_report.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF
            using (Document doc = new Document(inputPath))
            {
                // Convert to PDF/E‑1 using Document.Convert (core API, no Facades)
                doc.Convert(outputPath, PdfFormat.PDF_E_1, ConvertErrorAction.Delete);
            }

            // Validate the resulting PDF/E‑1 file and generate a report using Document.Validate
            using (Document pdfE1 = new Document(outputPath))
            {
                bool isCompliant = pdfE1.Validate(reportPath, PdfFormat.PDF_E_1);
                Console.WriteLine(isCompliant
                    ? "Validation succeeded."
                    : "Validation failed. See report for details.");
            }

            Console.WriteLine($"Conversion completed. PDF/E‑1 saved to '{outputPath}'.");
            Console.WriteLine($"Validation report generated at '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
