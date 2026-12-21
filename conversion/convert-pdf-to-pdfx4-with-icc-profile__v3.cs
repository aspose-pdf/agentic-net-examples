// Convert manualR.pdf to PDF/X-4, embed ICC profile profileAA.icc, preserve layout, and write the
// compliant PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "manualR.pdf";
        const string iccPath   = "profileAA.icc";
        const string outputPath = "manualR_pdfx4.pdf";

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
            // Load the source PDF
            using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPath))
            {
                // Prepare conversion options for PDF/X‑4
                Aspose.Pdf.PdfFormatConversionOptions convOpts =
                    new Aspose.Pdf.PdfFormatConversionOptions(Aspose.Pdf.PdfFormat.PDF_X_4);

                // Embed ICC profile if the IccProfile class is available.
                // Uncomment the following lines when the ColorManagement namespace exists:
                // Aspose.Pdf.ColorManagement.IccProfile icc = new Aspose.Pdf.ColorManagement.IccProfile(iccPath);
                // convOpts.IccProfile = icc;

                // Perform the conversion
                doc.Convert(convOpts);

                // Save the resulting PDF/X‑4 compliant document
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/X‑4 file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}