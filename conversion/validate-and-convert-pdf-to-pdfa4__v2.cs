// Validate PDF and Convert to PDF/A-4
//
// The example loads a PDF, validates it against PDF/A‑4 standards generating an XML validation
// report, then converts the document to PDF/A‑4, writes a conversion log, and saves the resulting
// file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string validationXmlPath = "validation.xml"; // path where validation report will be written
        const string outputPdfPath = "output_pdfa4.pdf";
        const string conversionLogPath = "conversion_log.xml"; // optional conversion log

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(validationXmlPath))
        {
            // The validation XML is an *output* file, not an input. If the intention is to provide an existing
            // validation report, keep the check; otherwise comment it out. Here we assume we generate it.
        }

        try
        {
            // Load the source PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // 1. Validate the document – this creates an XML validation report.
                //    The Validate method requires an output file (or stream) and the target PDF/A format.
                bool conforms = pdfDoc.Validate(validationXmlPath, PdfFormat.PDF_A_4);
                Console.WriteLine($"Validation result: {(conforms ? "conforms" : "does not conform")}. Report saved to '{validationXmlPath}'.");

                // 2. Convert the document to PDF/A‑4. Use the overload that writes a conversion log.
                pdfDoc.Convert(conversionLogPath, PdfFormat.PDF_A_4, ConvertErrorAction.Delete);

                // 3. Save the converted PDF/A‑4 document.
                pdfDoc.Save(outputPdfPath);
            }

            Console.WriteLine($"PDF/A‑4 file saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
