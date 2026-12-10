// Read PDF Encryption Info and Save to JSON
//
// Demonstrates how to load a PDF, retrieve its encryption status and password type using
// Aspose.Pdf.Facades.PdfFileInfo, and write the information to a JSON file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "securityInfo.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block
        using (PdfFileInfo fileInfo = new PdfFileInfo(inputPath))
        {
            // Read security properties
            bool isEncrypted = fileInfo.IsEncrypted;
            // PasswordType is an enum; convert to string for readability
            string passwordType = fileInfo.PasswordType.ToString();

            // Prepare an anonymous object for JSON serialization
            var securityInfo = new
            {
                IsEncrypted = isEncrypted,
                PasswordType = passwordType
            };

            // Serialize to JSON with indentation
            string json = JsonSerializer.Serialize(securityInfo, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
        }

        Console.WriteLine($"Security information saved to '{outputPath}'.");
    }
}