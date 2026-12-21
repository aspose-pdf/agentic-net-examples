// Convert PDFs to PDF/E‑1 and Generate Validation Reports
//
// Converts all PDF files in a folder to PDF/E‑1 compliance using Aspose.Pdf, saves the converted
// PDFs, and creates XML validation reports for each file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Folder containing the source PDFs
        const string sourceFolder = @"C:\sourceFolderC";
        // Folder where converted PDFs and validation reports will be saved
        const string outputFolder = @"C:\outputFolder";

        if (!Directory.Exists(sourceFolder))
        {
            Console.Error.WriteLine($"Source folder not found: {sourceFolder}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Get all PDF files in the source folder (non‑recursive)
        string[] pdfFiles = Directory.GetFiles(sourceFolder, "*.pdf", SearchOption.TopDirectoryOnly);

        foreach (string pdfPath in pdfFiles)
        {
            string baseName = Path.GetFileNameWithoutExtension(pdfPath);
            string convertedPdfPath = Path.Combine(outputFolder, $"{baseName}_PDFE1.pdf");
            string validationReportPath = Path.Combine(outputFolder, $"{baseName}_validation.xml");
            string conversionLogPath = Path.Combine(outputFolder, $"{baseName}_convert_log.xml");

            // ---------- Convert to PDF/E‑1 ----------
            using (Document doc = new Document(pdfPath))
            {
                // Convert the document to PDF/E‑1 compliance. The conversion log is written to a temporary XML file.
                doc.Convert(conversionLogPath, PdfFormat.PDF_E_1, ConvertErrorAction.Delete);
                doc.Save(convertedPdfPath);
            }

            // ---------- Validate the converted PDF/E‑1 ----------
            using (Document convertedDoc = new Document(convertedPdfPath))
            {
                // Generate an XML validation report. The method returns a bool indicating compliance, which we ignore here.
                convertedDoc.Validate(validationReportPath, PdfFormat.PDF_E_1);
            }
        }

        Console.WriteLine("All PDFs have been converted to PDF/E‑1 and validated.");
    }
}
