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