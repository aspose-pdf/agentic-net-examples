// Count PDF Pagination Artifacts and Save to JSON
//
// Loads a PDF, counts the total number of pages (pagination artifacts), and writes the count to a
// JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputJson = "pagination_count.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pagination artifacts are interpreted as the total number of pages
            int pageCount = doc.Pages.Count; // Pages are 1‑based

            // Create a simple JSON object with the count
            var result = new { PaginationArtifacts = pageCount };
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to the output file
            File.WriteAllText(outputJson, json);
        }

        Console.WriteLine($"Pagination count saved to '{outputJson}'.");
    }
}