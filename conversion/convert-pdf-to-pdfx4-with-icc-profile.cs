// Convert documentB.pdf to PDF/X-4 format employing the ICC profile profileA.icc and write the
// output file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "documentB.pdf";
        const string iccPath   = "profileA.icc";
        const string outputPath = "documentB_pdfx4.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(iccPath))
        {
            Console.Error.WriteLine($"ICC profile not found: {iccPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Attach the ICC profile as an OutputIntent – required for PDF/X‑4 compliance.
                doc.OutputIntents.Add(new OutputIntent(iccPath));

                // Convert the document to PDF/X‑4 format.
                PdfFormatConversionOptions options = new PdfFormatConversionOptions(PdfFormat.PDF_X_4);
                doc.Convert(options);

                // Save the converted PDF/X‑4 file.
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
