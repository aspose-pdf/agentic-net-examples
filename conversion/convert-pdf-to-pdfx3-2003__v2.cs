// Convert PDF to PDF/X-3:2003 Compliance
//
// Shows how to load a PDF with Aspose.Pdf, convert it to the PDF/X-3:2003 standard, and save the
// compliant document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "manualP.pdf";
        const string outputPath = "manualP_PDFX3.pdf";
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
                // Convert the document to PDF/X-3:2003.
                // The enum value PdfFormat.PDF_X_3 represents the PDF/X-3:2003 standard.
                doc.Convert(logPath, PdfFormat.PDF_X_3, ConvertErrorAction.Delete);

                // Save the converted, compliant PDF.
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/X-3:2003 compliant file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}