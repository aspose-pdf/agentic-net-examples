// Validate and Convert PDF to PDF/A-3b
//
// Loads a PDF, validates it for PDF/A-3b compliance, converts it to PDF/A-3b when valid, and saves
// the resulting file.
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
        const string outputPath = "output_pdfa3b.pdf";
        const string validationLog = "validation_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF, validate it against PDF/A‑3b compliance, then convert and save.
        using (Document doc = new Document(inputPath))
        {
            // Validate the source PDF. The method returns true if the document conforms to the specified format.
            bool isValid = doc.Validate(validationLog, PdfFormat.PDF_A_3B);
            if (!isValid)
            {
                Console.Error.WriteLine("PDF validation failed. See the validation log for details.");
                return;
            }

            // Convert to PDF/A‑3b; any conversion errors are written to the same log file.
            doc.Convert(validationLog, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Save the PDF/A‑3b file.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑3b file saved to '{outputPath}'.");
    }
}
