// Check PDF Open Password and Generate CSV Report
//
// Binds each PDF to PdfFileInfo, evaluates the HasOpenPassword property, and writes the outcome to
// a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF files – adjust as needed (e.g., read from args or a directory)
        string[] pdfFiles = new string[]
        {
            "sample1.pdf",
            "sample2.pdf",
            "sample3.pdf"
        };

        const string csvReportPath = "PasswordReport.csv";

        // Create CSV file with header
        using (StreamWriter writer = new StreamWriter(csvReportPath, false))
        {
            writer.WriteLine("FilePath,HasOpenPassword");

            foreach (string pdfPath in pdfFiles)
            {
                if (!File.Exists(pdfPath))
                {
                    Console.Error.WriteLine($"File not found: {pdfPath}");
                    continue;
                }

                try
                {
                    // Bind the PDF to PdfFileInfo to inspect its security attributes
                    PdfFileInfo info = new PdfFileInfo();
                    info.BindPdf(pdfPath);

                    // HasOpenPassword indicates whether the PDF is protected with an opening password
                    bool hasPassword = info.HasOpenPassword;

                    // Write result to CSV
                    writer.WriteLine($"{EscapeCsv(pdfPath)},{hasPassword}");
                }
                catch (Exception ex)
                {
                    // Log error and write a placeholder entry indicating failure
                    Console.Error.WriteLine($"Error processing '{pdfPath}': {ex.Message}");
                    writer.WriteLine($"{EscapeCsv(pdfPath)},Error");
                }
            }
        }

        Console.WriteLine($"CSV report generated at '{csvReportPath}'.");
    }

    // Helper to escape commas and quotes in CSV fields
    static string EscapeCsv(string field)
    {
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
        {
            field = field.Replace("\"", "\"\"");
            return $"\"{field}\"";
        }
        return field;
    }
}