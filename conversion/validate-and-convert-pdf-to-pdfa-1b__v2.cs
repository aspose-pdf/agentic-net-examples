// Validate and Convert PDF to PDF/A-1b
//
// The example loads a PDF file, validates it for PDF/A-1b compliance, logs any validation issues,
// converts the document to PDF/A-1b, and saves the resulting file.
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
        const string outputPath = "output_pdfa1b.pdf";
        const string validationLogPath = "validation_log.xml";
        const string conversionLogPath = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Validate the PDF against PDF/A-1b compliance. The method returns a bool.
                bool isValid = doc.Validate(validationLogPath, PdfFormat.PDF_A_1B);
                if (!isValid)
                {
                    Console.Error.WriteLine("PDF validation failed. See validation log for details.");
                    // Continue with conversion even if validation failed, as per original intent.
                }

                // Convert to PDF/A-1b; log any conversion issues
                doc.Convert(conversionLogPath, PdfFormat.PDF_A_1B, ConvertErrorAction.Delete);

                // Save the resulting PDF/A-1b file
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
