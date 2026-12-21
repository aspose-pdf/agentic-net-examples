// Validate and Convert PDF to PDF/A‑4
//
// Loads a PDF file, validates it for PDF/A‑4 compliance, converts it to PDF/A‑4 format, and saves
// the resulting PDF/A‑4 document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_pdfa4.pdf";
        const string logPath = "validation_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Validate the PDF against PDF/A‑4 compliance. The method writes a validation report to logPath
                // and returns a boolean indicating whether the document conforms.
                bool isValid = doc.Validate(logPath, PdfFormat.PDF_A_4);
                Console.WriteLine($"Validation completed. Conforms to PDF/A‑4: {isValid}");

                // Convert the document to PDF/A‑4. The conversion log is written to the same log file.
                doc.Convert(logPath, PdfFormat.PDF_A_4, ConvertErrorAction.Delete);

                // Save the converted PDF/A‑4 file
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/A‑4 file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
