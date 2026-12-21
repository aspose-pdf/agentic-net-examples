// Convert PDF to PDF/A-3b with Auto Tagging
//
// Shows how to enable automatic tagging, convert a PDF to PDF/A‑3b format, log conversion issues,
// and save the resulting file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_pdfa3b.pdf";
        const string logPath    = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Enable automatic tagging for the document
        AutoTaggingSettings.Default.EnableAutoTagging = true;

        // Load the source PDF, convert to PDF/A‑3b, and save the result
        using (Document doc = new Document(inputPath))
        {
            // Convert to PDF/A‑3b; log any conversion issues to logPath
            doc.Convert(logPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Save the converted PDF/A‑3b document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑3b file saved to '{outputPath}'.");
    }
}