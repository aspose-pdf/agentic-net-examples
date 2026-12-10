// Read PDF Password Type and Save to JSON
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileInfo to obtain the password protection type of
// a PDF document and write that information to a JSON file.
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