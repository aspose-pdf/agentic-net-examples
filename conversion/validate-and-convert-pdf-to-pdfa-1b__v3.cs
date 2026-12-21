// Validate PDF and Convert to PDF/A‑1b
//
// The example loads a PDF, generates a validation XML report, converts the document to PDF/A‑1b
// format while logging conversion errors, and saves the resulting file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for ConvertErrorAction

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_pdfa.pdf";
        const string validationXmlPath = "validation.xml";
        const string conversionLogPath = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // -----------------------------------------------------------------
            // Validate the PDF and write the validation report to an XML file
            // -----------------------------------------------------------------
            // Document.Validate writes an XML report and returns a bool indicating
            // conformance. The return value is ignored because we only need the XML.
            doc.Validate(validationXmlPath, PdfFormat.PDF_A_1B);

            // ---------------------------------------------------------------
            // Convert the document to PDF/A‑1b
            // ---------------------------------------------------------------
            // The PdfFormatConversionOptions class does not expose a
            // ValidationXmlPath property in the supported Aspose.Pdf version.
            // Instead, use the Document.Convert overload that accepts a log file,
            // the target format and an error‑handling action.
            doc.Convert(conversionLogPath, PdfFormat.PDF_A_1B, ConvertErrorAction.Delete);

            // Save the converted PDF/A‑1b document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑1b file saved to '{outputPath}'.");
    }
}
