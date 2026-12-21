// Convert PDF to PDF/X-4 with ICC Profile
//
// Demonstrates converting a PDF to PDF/X‑4 compliance using an external ICC profile and saving the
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
        const string inputPdf   = "reportC.pdf";
        const string iccProfile = "profileB.icc";
        const string outputPdf  = "reportC_pdfx4.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        if (!File.Exists(iccProfile))
        {
            Console.Error.WriteLine($"ICC profile not found: {iccProfile}");
            return;
        }

        try
        {
            // Load the source PDF
            using (Document doc = new Document(inputPdf))
            {
                // Configure conversion to PDF/X‑4 with the external ICC profile
                PdfFormatConversionOptions convOptions = new PdfFormatConversionOptions(PdfFormat.PDF_X_4)
                {
                    OutputIntent = new OutputIntent(iccProfile) // attach ICC profile
                };

                // Perform the conversion
                doc.Convert(convOptions);

                // Save the PDF/X‑4 compliant document
                doc.Save(outputPdf);
            }

            Console.WriteLine($"PDF/X‑4 file saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}