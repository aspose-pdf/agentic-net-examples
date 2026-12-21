// Convert PDF to PDF/X-1a:2003 Format
//
// Shows how to load a PDF with Aspose.Pdf, convert it to PDF/X-1a:2003 compliance, and save the
// resulting file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "sourceC.pdf";
        const string outputPath = "sourceC_pdfx1a.pdf";
        const string logPath    = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF.
            using (Document doc = new Document(inputPath))
            {
                // Convert to PDF/X-1a:2003 format.
                doc.Convert(logPath, PdfFormat.PDF_X_1A, ConvertErrorAction.Delete);

                // Save the converted document.
                doc.Save(outputPath);
            }

            Console.WriteLine($"Conversion successful. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}