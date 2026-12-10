// List PDFs Requiring Edit Password to CSV
//
// The example scans a folder for PDF files, binds each to PdfFileInfo, checks the HasEditPassword
// flag, and writes a CSV listing the files that require an edit password.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Folder containing PDF files to evaluate
        const string inputFolder = "pdfs";

        // Output CSV file path
        const string csvPath = "files_needing_edit_password.csv";

        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Folder not found: {inputFolder}");
            return;
        }

        // Build CSV content
        StringBuilder csvBuilder = new StringBuilder();
        csvBuilder.AppendLine("FilePath,HasEditPassword");

        // Enumerate all PDF files recursively
        foreach (string pdfFile in Directory.EnumerateFiles(inputFolder, "*.pdf", SearchOption.AllDirectories))
        {
            // Bind PdfFileInfo to the current PDF file
            PdfFileInfo fileInfo = new PdfFileInfo();
            fileInfo.BindPdf(pdfFile);

            // Check if the PDF requires an edit password
            bool hasEditPassword = fileInfo.HasEditPassword;

            if (hasEditPassword)
            {
                // Add entry to CSV
                csvBuilder.AppendLine($"{pdfFile},True");
            }
        }

        // Write CSV to disk
        File.WriteAllText(csvPath, csvBuilder.ToString());

        Console.WriteLine($"CSV file created at: {csvPath}");
    }
}