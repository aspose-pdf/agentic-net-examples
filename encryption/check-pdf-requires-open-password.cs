// Check if PDF Requires an Open Password
//
// Demonstrates how to load a PDF with Aspose.Pdf, detect whether it is protected by an open
// password, and write the boolean result to a JSON file.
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
        const string inputPdfPath = "encrypted.pdf";
        const string outputJsonPath = "requiresPassword.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        bool requiresPassword = false;

        try
        {
            // Attempt to open the PDF without a password.
            // If the document is encrypted and requires an open password,
            // Aspose.Pdf will throw InvalidPasswordException.
            using (Document doc = new Document(inputPdfPath))
            {
                // Document opened successfully – no password needed.
            }
        }
        catch (InvalidPasswordException)
        {
            // The PDF requires an open password.
            requiresPassword = true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
            return;
        }

        // Serialize the result to JSON.
        var result = new { RequiresPassword = requiresPassword };
        string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

        try
        {
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"Result written to {outputJsonPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write JSON file: {ex.Message}");
        }
    }
}