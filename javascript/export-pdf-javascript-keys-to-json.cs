// Export PDF JavaScript Keys to JSON
//
// Loads a PDF, extracts all JavaScript entry names from the document, and writes them to a
// formatted JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputJsonPath = "javascript_keys.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // Document.JavaScript.Keys returns a collection of all JavaScript names in the PDF
                ICollection<string> jsKeys = doc.JavaScript.Keys;

                // Convert the collection to a List for easier JSON serialization
                List<string> keysList = new List<string>(jsKeys);

                // Serialize the list to a formatted JSON string
                string json = JsonSerializer.Serialize(
                    keysList,
                    new JsonSerializerOptions { WriteIndented = true });

                // Write the JSON to the output file
                File.WriteAllText(outputJsonPath, json);
            }

            Console.WriteLine($"JavaScript keys exported to '{outputJsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}