// Get Dimensions of PDF Page 6 and Save to JSON
//
// Loads a PDF, extracts the width and height of page six, and writes the dimensions to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Page6Info.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document has fewer than 6 pages.");
                return;
            }

            Page page = doc.Pages[6];

            // Retrieve page dimensions (points)
            double width = page.PageInfo.Width;
            double height = page.PageInfo.Height;

            // Prepare an anonymous object for JSON serialization
            var pageInfo = new
            {
                Width = width,
                Height = height,
                Unit = "points"
            };

            // Serialize to JSON with indentation for readability
            string json = JsonSerializer.Serialize(pageInfo, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
        }

        Console.WriteLine($"Page 6 dimensions saved to '{outputPath}'.");
    }
}