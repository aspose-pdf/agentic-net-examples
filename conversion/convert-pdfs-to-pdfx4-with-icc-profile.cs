// Convert PDFs to PDF/X‑4 with ICC Profile
//
// Demonstrates loading PDF files, converting each to PDF/X‑4 format while applying an ICC color
// profile, and saving the compliant PDFs to an output folder.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input directory containing PDF files
        const string archivePath = @"archiveI";
        // ICC profile to be applied
        const string iccProfilePath = @"profileN.icc";
        // Output directory for PDF/X‑4 compliant files
        const string outputDir = @"ConvertedPDFX4";

        if (!Directory.Exists(archivePath))
        {
            Console.Error.WriteLine($"Input directory not found: {archivePath}");
            return;
        }

        if (!File.Exists(iccProfilePath))
        {
            Console.Error.WriteLine($"ICC profile not found: {iccProfilePath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Iterate over all PDF files in the source archive
        foreach (string pdfFile in Directory.GetFiles(archivePath, "*.pdf"))
        {
            string fileName = Path.GetFileNameWithoutExtension(pdfFile);
            string outputPath = Path.Combine(outputDir, $"{fileName}_PDFX4.pdf");

            try
            {
                // Load the source PDF
                using (Document doc = new Document(pdfFile))
                {
                    // Prepare conversion options for PDF/X‑4 and attach ICC profile
                    var convOptions = new PdfFormatConversionOptions(PdfFormat.PDF_X_4)
                    {
                        IccProfileFileName = iccProfilePath
                    };

                    // Perform the conversion using the correct overload
                    doc.Convert(convOptions);

                    // Save the converted PDF/X‑4 document. SaveFormat.Pdf is the standard PDF output.
                    doc.Save(outputPath, SaveFormat.Pdf);
                }

                Console.WriteLine($"Converted: {pdfFile} → {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to convert '{pdfFile}': {ex.Message}");
            }
        }
    }
}
