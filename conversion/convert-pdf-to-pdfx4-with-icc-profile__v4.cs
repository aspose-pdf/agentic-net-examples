// Convert PDF to PDF/X-4 with ICC Profile
//
// Shows how to load a PDF, convert it to PDF/X‑4 format while attaching an ICC profile to keep
// original colors, and save the resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf   = "brochureT.pdf";
        const string iccProfile = "profileAC.icc";
        const string outputPdf  = "brochureT_pdfx4.pdf";
        // Log file generation is not required for the current Aspose.Pdf API version.

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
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
                // Prepare conversion options for PDF/X‑4
                var convOpts = new PdfFormatConversionOptions(PdfFormat.PDF_X_4)
                {
                    // Attach the ICC profile as OutputIntent. The default behavior keeps original colors.
                    IccProfileFileName = iccProfile
                };

                // Perform the conversion to PDF/X‑4
                doc.Convert(convOpts);

                // Save the resulting PDF/X‑4 document
                doc.Save(outputPdf);
            }

            Console.WriteLine($"Conversion completed. Output saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
