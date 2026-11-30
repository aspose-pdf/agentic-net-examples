using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string jsonPath = "passwordType.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load PDF file information using Aspose.Pdf.Facades
        PdfFileInfo pdfInfo = new PdfFileInfo(pdfPath);

        // Retrieve the password type (enum) and convert to string
        string passwordType = pdfInfo.PasswordType.ToString();

        // Create a simple JSON object with the password type
        string json = JsonSerializer.Serialize(
            new { PasswordType = passwordType },
            new JsonSerializerOptions { WriteIndented = true });

        // Write JSON to file
        File.WriteAllText(jsonPath, json);

        Console.WriteLine($"Password type saved to '{jsonPath}'.");
    }
}