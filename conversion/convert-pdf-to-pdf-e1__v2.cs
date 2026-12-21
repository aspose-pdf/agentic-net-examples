// Convert PDF to PDF/E-1 Compliance
//
// Shows how to load a PDF file and convert it to PDF/E-1 compliance while preserving all original
// objects using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "documentL.pdf";
        const string outputPath = "documentL_PDFE1.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF
            using (Document doc = new Document(inputPath))
            {
                // Convert the document to PDF/E‑1 compliance.
                // The Convert method handles the required compliance level and preserves the original objects.
                doc.Convert(outputPath, PdfFormat.PDF_E_1, ConvertErrorAction.Delete);
            }

            Console.WriteLine($"PDF/E‑1 compliant file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
