// Convert PDF to PDF/X-4
//
// Demonstrates how to load a PDF with Aspose.Pdf, convert it to PDF/X-4 format, and save the
// resulting file while logging conversion details.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "sourceK.pdf";
        const string outputPath = "sourceK_PDFX4.pdf";
        const string logPath    = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Convert the document to PDF/X-4 format.
                // The conversion log is written to logPath.
                doc.Convert(logPath, PdfFormat.PDF_X_4, ConvertErrorAction.Delete);

                // Save the converted PDF. No SaveOptions needed for PDF output.
                doc.Save(outputPath);
            }

            Console.WriteLine($"Conversion complete. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}