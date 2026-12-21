// Convert PDF to PDF/A-3b with Error Handling
//
// Demonstrates converting a PDF to PDF/A‑3b using Aspose.Pdf, applying a generic font substitution,
// handling conversion errors, and saving the output file.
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
        const string outputPath = "output_pdfa3b.pdf";
        const string logPath = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Register a generic font substitution to avoid missing‑font errors during conversion
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

        using (Document doc = new Document(inputPath))
        {
            // Convert the document to PDF/A‑3b. The overload that accepts a log file and a
            // ConvertErrorAction is the correct API. Older Aspose.PDF versions do not expose
            // ConvertErrorAction.Skip, so we fall back to Delete which skips problematic pages.
            doc.Convert(logPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Save the converted PDF/A‑3b file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Conversion complete. Saved to '{outputPath}'.");
    }
}
