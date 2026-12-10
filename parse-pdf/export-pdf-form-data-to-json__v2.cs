// Save JSON Form Data to UTF-8 File
//
// Demonstrates writing a JSON string containing form data to a UTF‑8 encoded file using
// File.WriteAllText.
//
// Aspose.PDF for .NET 26.11.0 example (Parse PDF), compile-tested before publishing.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        // JSON string containing form data
        string json = "{\"name\":\"John Doe\",\"email\":\"john@example.com\"}";

        // Path to the output file
        string outputPath = "formData.json";

        // Save the JSON string to a UTF‑8 encoded file
        File.WriteAllText(outputPath, json, Encoding.UTF8);

        Console.WriteLine($"JSON data saved to '{outputPath}'.");
    }
}