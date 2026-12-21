// Convert PDF to PDF/A-3b with Validation XML and Auto-Tagging
//
// The example loads a PDF, binds a validation XML file, enables auto‑tagging, converts the document
// to PDF/A‑3b format while generating a conversion log, and saves the result.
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
        const string validationXmlPath = "validation.xml";
        const string outputPdfPath = "output_pdfa3b.pdf";
        const string conversionLogPath = "conversion_log.xml";

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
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
            // Bind the validation XML used for PDF/A validation (Aspose.Pdf uses BindXml instead of ValidationXml property)
            doc.BindXml(validationXmlPath);

            // (Optional) Perform validation – uncomment if you need the result
            // var validationResult = doc.Validate();

            // Enable auto‑tagging globally (static settings)
            AutoTaggingSettings.Default.EnableAutoTagging = true;

            // Convert the document to PDF/A‑3b, generating a conversion log
            doc.Convert(conversionLogPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Save the converted PDF/A‑3b document
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF/A‑3b file saved to '{outputPdfPath}'.");
    }
}
