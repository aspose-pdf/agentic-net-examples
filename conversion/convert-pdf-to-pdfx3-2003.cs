// Convert PDF to PDF/X-3:2003 with Aspose.Pdf
//
// Demonstrates converting an existing PDF to PDF/X-3:2003 compliance, removing invalid objects,
// logging conversion details, and saving the output using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "specificationJ.pdf";
        const string outputPath = "specificationJ_pdfx3.pdf";
        const string logPath = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Convert to PDF/X-3:2003, removing invalid objects and writing a log.
                doc.Convert(logPath, PdfFormat.PDF_X_3, ConvertErrorAction.Delete);
                // Save the converted PDF.
                doc.Save(outputPath);
            }

            Console.WriteLine($"Conversion completed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}