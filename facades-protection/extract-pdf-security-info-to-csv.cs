// Extract PDF Security Information and Write to CSV
//
// Demonstrates how to bind a PDF file to Aspose.Pdf.Facades.PdfFileInfo, read its encryption and
// password details, and output the results into a CSV summary file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file and output CSV file paths
        const string pdfPath = "input.pdf";
        const string csvPath = "summary.csv";

        // Verify the PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind the PDF to PdfFileInfo to read security information
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(pdfPath);

        // Retrieve required properties
        bool isEncrypted      = pdfInfo.IsEncrypted;
        string passwordType   = pdfInfo.PasswordType.ToString(); // enum -> string
        bool hasOpenPassword  = pdfInfo.HasOpenPassword;
        bool hasEditPassword  = pdfInfo.HasEditPassword;

        // Prepare CSV content
        string header = "FilePath,IsEncrypted,PasswordType,HasOpenPassword,HasEditPassword";
        string line   = $"{pdfPath},{isEncrypted},{passwordType},{hasOpenPassword},{hasEditPassword}";

        try
        {
            // Write header and data line to the CSV file
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                writer.WriteLine(header);
                writer.WriteLine(line);
            }

            Console.WriteLine($"Summary written to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write CSV: {ex.Message}");
        }
    }
}