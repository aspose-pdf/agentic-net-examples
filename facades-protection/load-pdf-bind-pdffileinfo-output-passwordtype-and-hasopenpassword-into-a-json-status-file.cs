// Load Pdf Bind Pdffileinfo Output Passwordtype And Hasopenpassword Into A Json Status File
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
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "status.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Bind the PDF file to PdfFileInfo to read security information
            PdfFileInfo fileInfo = new PdfFileInfo();
            fileInfo.BindPdf(inputPdfPath);

            // Gather required properties
            var status = new
            {
                PasswordType = fileInfo.PasswordType.ToString(),
                HasOpenPassword = fileInfo.HasOpenPassword
            };

            // Serialize to JSON (indented for readability)
            string json = JsonSerializer.Serialize(status, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputJsonPath, json);

            Console.WriteLine($"Status written to '{outputJsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}