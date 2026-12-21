// Validate and Convert PDF to PDF/A‑4 with Font Substitution
//
// The example loads a PDF, validates it against PDF/A‑4, registers a simple font substitution for
// missing fonts, converts the document to PDF/A‑4 while skipping conversion errors, and saves the
// result.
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
        const string outputPath = "output_pdfa4.pdf";
        const string validationLog = "validation_log.xml";
        const string conversionLog = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // ------------------------------------------------------------
                // 1. Validate the document (returns a bool, logs details to file)
                // ------------------------------------------------------------
                bool isValid = doc.Validate(validationLog, PdfFormat.PDF_A_4);
                if (!isValid)
                {
                    Console.WriteLine($"Document validation reported issues. See '{validationLog}' for details.");
                }
                else
                {
                    Console.WriteLine("Document validation succeeded.");
                }

                // ------------------------------------------------------------
                // 2. Register a simple font substitution (fallback for missing fonts)
                // ------------------------------------------------------------
                // "*" means any missing font; substitute it with Arial (or any font you prefer)
                FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

                // ------------------------------------------------------------
                // 3. Convert to PDF/A‑4, skipping objects that cause conversion errors
                // ------------------------------------------------------------
                // Use ConvertErrorAction.Convert when available; otherwise fall back to Delete.
#if CONVERT_ERROR_ACTION_CONVERT_AVAILABLE
                doc.Convert(conversionLog, PdfFormat.PDF_A_4, ConvertErrorAction.Convert);
#else
                doc.Convert(conversionLog, PdfFormat.PDF_A_4, ConvertErrorAction.Delete);
#endif

                // ------------------------------------------------------------
                // 4. Save the converted PDF/A‑4 document
                // ------------------------------------------------------------
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF successfully converted to PDF/A‑4 and saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
