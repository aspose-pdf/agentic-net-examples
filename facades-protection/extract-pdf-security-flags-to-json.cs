using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputJson = "pdf_security_config.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind PdfFileInfo to the PDF document
        PdfFileInfo fileInfo = new PdfFileInfo();
        fileInfo.BindPdf(inputPath);

        // Retrieve password protection flags
        bool hasOpenPassword = fileInfo.HasOpenPassword;
        bool hasEditPassword = fileInfo.HasEditPassword;

        // Prepare object for JSON serialization
        var config = new
        {
            HasOpenPassword = hasOpenPassword,
            HasEditPassword = hasEditPassword
        };

        // Serialize with indentation for readability
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(config, jsonOptions);

        // Write JSON configuration to file
        File.WriteAllText(outputJson, json);

        Console.WriteLine($"Security flags saved to '{outputJson}'.");
    }
}