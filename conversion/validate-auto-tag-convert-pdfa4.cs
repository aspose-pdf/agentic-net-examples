// Convert PDF to PDF/A‑4 with Validation and Auto‑Tagging
//
// Loads a PDF, binds a validation XML file, enables automatic accessibility tagging, converts the
// document to PDF/A‑4 while generating a conversion log, and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged; // for AutoTaggingSettings

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output_pdfa4.pdf";
        const string validationXmlPath = "validation.xml";
        const string conversionLogPath = "conversion_log.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(validationXmlPath))
        {
            Console.Error.WriteLine($"Validation XML not found: {validationXmlPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Bind the validation XML file to the document (correct API)
            doc.BindXml(validationXmlPath);

            // Enable automatic tagging for accessibility
            AutoTaggingSettings.Default.EnableAutoTagging = true;

            // Convert the document to PDF/A‑4. The overload writes a conversion log.
            doc.Convert(conversionLogPath, PdfFormat.PDF_A_4, ConvertErrorAction.Delete);

            // Save the converted PDF/A‑4 document
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF/A‑4 file saved to '{outputPdfPath}'.");
    }
}
