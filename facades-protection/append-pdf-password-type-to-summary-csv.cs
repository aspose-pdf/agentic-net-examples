// Append PDF Password Type to Summary CSV
//
// Demonstrates how to bind a PDF file to PdfFileInfo, retrieve its PasswordType, and append the
// result to an existing CSV summary file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;   // PdfFileInfo resides here

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string pdfPath      = "input.pdf";
        const string csvSummary   = "summary.csv";

        // Verify PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Bind PdfFileInfo to the PDF to retrieve metadata such as PasswordType
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(pdfPath);                     // No using – PdfFileInfo is not IDisposable

        // Retrieve the password type (None, User, Owner, or Both)
        string passwordType = pdfInfo.PasswordType.ToString();

        // Prepare CSV line: file name and password type
        string csvLine = $"{Path.GetFileName(pdfPath)},{passwordType}{Environment.NewLine}";

        try
        {
            // Append the line to the summary CSV file (creates the file if it does not exist)
            File.AppendAllText(csvSummary, csvLine);
            Console.WriteLine($"Appended info to '{csvSummary}': {csvLine.Trim()}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write to CSV: {ex.Message}");
        }
    }
}