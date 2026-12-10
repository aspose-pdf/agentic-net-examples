// Inspect PDF Security and Generate JSON Report
//
// Shows how to use Aspose.Pdf.Facades.PdfFileInfo to read a PDF's security settings (password type,
// open and edit passwords) and write the results to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF to inspect and output JSON report file
        const string inputPdfPath = "input.pdf";
        const string reportJsonPath = "security_report.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable – wrap in using for deterministic disposal
        using (PdfFileInfo fileInfo = new PdfFileInfo())
        {
            // Bind the PDF file to the PdfFileInfo instance
            fileInfo.BindPdf(inputPdfPath);

            // Gather security information
            var report = new
            {
                FileName = Path.GetFileName(inputPdfPath),
                PasswordType = fileInfo.PasswordType.ToString(),
                HasOpenPassword = fileInfo.HasOpenPassword,
                HasEditPassword = fileInfo.HasEditPassword
            };

            // Serialize the report to JSON (indented for readability)
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(reportJsonPath, json);
        }

        Console.WriteLine($"Security report written to '{reportJsonPath}'.");
    }
}