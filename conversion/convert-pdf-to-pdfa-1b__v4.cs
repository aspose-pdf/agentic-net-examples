// Convert PDF to PDF/A‑1B and Save
//
// Demonstrates loading a PDF with Aspose.Pdf, converting it to PDF/A‑1B format while generating a
// conversion log, and saving the resulting PDF/A document to a file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdf  = "input.pdf";
        const string outputPdf = "output_pdfa.pdf";
        const string logFile   = "conversion_log.xml";

        // Verify the source file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Source file not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Convert the document to PDF/A‑1B.
                // The overload writes a conversion log and applies the PDF/A profile.
                doc.Convert(logFile, PdfFormat.PDF_A_1B, ConvertErrorAction.Delete);

                // Save the resulting PDF/A document.
                doc.Save(outputPdf);
            }

            Console.WriteLine($"PDF/A document saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}