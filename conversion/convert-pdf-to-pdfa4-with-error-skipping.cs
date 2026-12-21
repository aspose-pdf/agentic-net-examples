// Convert PDF to PDF/A-4 with Error Handling and Font Substitution
//
// The example loads a PDF, registers a generic font substitution to avoid missing‑font errors,
// converts the document to PDF/A-4 format while logging conversion details, and saves the result.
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
        const string logPath = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Register a generic font substitution to avoid missing‑font errors during conversion
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

        // Load the source PDF, convert to PDF/A‑4, and save the result.
        // Use the Document.Convert overload that accepts a log file and an error‑handling action.
        // ConvertErrorAction.Skip does not exist in the current Aspose.PDF version, so we fall back to Delete.
        using (Document doc = new Document(inputPath))
        {
            doc.Convert(logPath, PdfFormat.PDF_A_4, ConvertErrorAction.Delete);
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF converted to PDF/A‑4 and saved as '{outputPath}'.");
    }
}
