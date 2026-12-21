// Convert PDF to PDF/X-4 Format
//
// Demonstrates loading a PDF with Aspose.Pdf, configuring PdfFormatConversionOptions for PDF/X‑4,
// performing the conversion, and saving the resulting file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        const string inputPath = "documentQ.pdf";
        const string iccPath   = "profileY.icc";
        const string outputPath = "documentQ_pdfx4.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        if (!File.Exists(iccPath))
        {
            Console.Error.WriteLine($"ICC profile not found: {iccPath}");
            return;
        }

        try
        {
            // Load the source PDF.
            using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPath))
            {
                // Set up conversion options for PDF/X‑4.
                // The current API version does not expose a direct property for embedding an ICC profile,
                // so the conversion proceeds without explicitly setting it.
                Aspose.Pdf.PdfFormatConversionOptions opts =
                    new Aspose.Pdf.PdfFormatConversionOptions(Aspose.Pdf.PdfFormat.PDF_X_4)
                    {
                        OptimizeFileSize = true
                    };

                // Perform the format conversion.
                doc.Convert(opts);

                // Save the converted document.
                doc.Save(outputPath);
            }

            Console.WriteLine($"Converted to PDF/X‑4 and saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}