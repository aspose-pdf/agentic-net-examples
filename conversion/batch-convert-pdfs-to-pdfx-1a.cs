// Batch Convert PDFs to PDF/X-1a Using Aspose.Pdf
//
// Demonstrates processing all PDF files in a folder, applying optional font substitution, and
// converting each document to PDF/X-1a:2001 format with Aspose.Pdf, then saving the compliant
// files.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for FontRepository (optional)

class BatchPdfX1aConverter
{
    static void Main()
    {
        // Folder containing source PDFs
        const string batchFolderE = @"C:\BatchFolderE";
        // Folder to store converted PDF/X‑1a files
        const string outputFolder = @"C:\BatchFolderE\PdfX1a";
        // Path to the ICC profile – kept for reference; this version of Aspose.Pdf does not expose a direct property to set it.
        const string iccProfilePath = @"C:\Profiles\profileL.icc";

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Optional: register a generic font substitution to avoid missing‑font issues during conversion
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

        // Process each PDF file in the source folder
        foreach (string pdfPath in Directory.GetFiles(batchFolderE, "*.pdf"))
        {
            string fileName = Path.GetFileNameWithoutExtension(pdfPath);
            string outputPath = Path.Combine(outputFolder, $"{fileName}_pdfx1a.pdf");
            string logPath = Path.Combine(outputFolder, $"{fileName}_conversion_log.xml");

            try
            {
                using (Document doc = new Document(pdfPath))
                {
                    // Convert to PDF/X‑1a:2001. The overload that accepts a log file and an error‑handling action
                    // is the supported way in older Aspose.Pdf versions (the IccProfilePath property is not available).
                    doc.Convert(logPath, PdfFormat.PDF_X_1A, ConvertErrorAction.Delete);

                    // Save the converted document
                    doc.Save(outputPath);
                }

                Console.WriteLine($"Converted: {pdfPath} → {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error converting '{pdfPath}': {ex.Message}");
            }
        }

        Console.WriteLine("Batch conversion to PDF/X‑1a completed.");
    }
}
