// Check PDF Encryption and Generate JSON Report
//
// The example loads a PDF using Aspose.Pdf, determines whether it is encrypted, and creates a JSON
// report containing the file name and encryption flag.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "encrypted_input.pdf";
        const string reportPath   = "encryption_report.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF (encrypted or not) inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // Prepare the report object
                var report = new
                {
                    FileName    = Path.GetFileName(inputPdfPath),
                    IsEncrypted = doc.IsEncrypted
                };

                // Serialize to JSON with indentation
                string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

                // Write the JSON report to disk
                File.WriteAllText(reportPath, json);
                Console.WriteLine($"Report generated: {reportPath}");
            }
        }
        catch (InvalidPasswordException ex)
        {
            // The PDF is encrypted and a password is required
            Console.Error.WriteLine($"Password required to open the PDF: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}