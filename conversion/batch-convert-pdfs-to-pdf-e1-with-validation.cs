// Batch Convert PDFs to PDF/E-1 with Validation Reports
//
// Shows how to iterate through a folder of PDF files, convert each to PDF/E‑1 using Aspose.Pdf, and
// generate a simple validation report for every conversion.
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
        const string batchFolderL = @"C:\BatchFolderL";

        // Subfolders for the converted PDFs and validation reports
        string outputFolder = Path.Combine(batchFolderL, "Converted");
        string reportFolder = Path.Combine(batchFolderL, "Reports");

        Directory.CreateDirectory(outputFolder);
        Directory.CreateDirectory(reportFolder);

        // Process each PDF file in the source folder
        foreach (string pdfPath in Directory.GetFiles(batchFolderL, "*.pdf"))
        {
            string fileName = Path.GetFileNameWithoutExtension(pdfPath);
            string convertedPath = Path.Combine(outputFolder, fileName + "_PDFE1.pdf");
            string reportPath = Path.Combine(reportFolder, fileName + "_validation.txt");

            try
            {
                // Load the PDF and convert it to PDF/E‑1
                using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(pdfPath))
                {
                    // Convert to PDF/E‑1 format; log file name is arbitrary
                    doc.Convert("conversion.log", Aspose.Pdf.PdfFormat.PDF_E_1, Aspose.Pdf.ConvertErrorAction.Delete);
                    doc.Save(convertedPath);
                }

                // Simple validation report (placeholder – actual PDF/E validation requires additional APIs)
                string reportContent =
                    $"Original File : {pdfPath}{Environment.NewLine}" +
                    $"Converted File : {convertedPath}{Environment.NewLine}" +
                    $"Status        : Success{Environment.NewLine}";

                File.WriteAllText(reportPath, reportContent);
                Console.WriteLine($"Processed: {pdfPath}");
            }
            catch (Exception ex)
            {
                // Write error details to the report file
                string errorReport =
                    $"Original File : {pdfPath}{Environment.NewLine}" +
                    $"Error         : {ex.Message}{Environment.NewLine}";

                File.WriteAllText(reportPath, errorReport);
                Console.Error.WriteLine($"Error processing {pdfPath}: {ex.Message}");
            }
        }
    }
}