// Convert PDF 1.3 to PDF 2.0 preserving document info
//
// Demonstrates how to upgrade a PDF file from version 1.3 to version 2.0 using Aspose.Pdf while
// automatically preserving all Document.Info fields.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Pdf13ToPdf2.pdf";
        const string logPath = "conversion_log.xml"; // temporary conversion log

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF (assumed to be PDF 1.3)
            using (Document doc = new Document(inputPath))
            {
                // Upgrade the PDF version to 2.0 using Document.Convert
                // Document.Version is read‑only; the correct way is to call Convert with PdfFormat.v_2_0
                doc.Convert(logPath, PdfFormat.v_2_0, ConvertErrorAction.Delete);

                // All Document.Info fields are preserved automatically during conversion
                doc.Save(outputPath);
            }

            Console.WriteLine($"Converted PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
