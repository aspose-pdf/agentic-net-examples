// Convert PDF to PDF/A-3b with Simple Font Substitution
//
// The example loads a PDF, configures a SimpleFontSubstitution for missing fonts, converts the
// document to PDF/A‑3b format while generating a conversion log, and saves the resulting file.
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure simple font substitution for any missing fonts.
            // The SimpleFontSubstitution ctor requires the original font name,
            // the substitute font name, and a bool indicating whether the
            // substitution should be bold. Here we substitute "MissingFontName"
            // with the system Arial font without forcing bold.
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("MissingFontName", "Arial", false));

            // Convert the document to PDF/A‑3b (PDF_A_3B) format.
            // The conversion log will be written to logPath.
            doc.Convert(logPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Save the converted PDF/A‑3b document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑3b file saved to '{outputPath}'.");
    }
}
