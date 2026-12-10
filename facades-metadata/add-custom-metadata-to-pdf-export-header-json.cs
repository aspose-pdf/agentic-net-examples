// Add Custom Metadata to PDF and Export Header to JSON
//
// The example demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, add a custom
// metadata entry, retrieve the document header collection, and serialize it to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputJson = "ProjectMetadata.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF information using the Facades API
        using (PdfFileInfo info = new PdfFileInfo())
        {
            // Associate the PDF file with the PdfFileInfo instance
            info.BindPdf(inputPath);

            // Add custom metadata entry
            info.SetMetaInfo("ProjectID", "12345");

            // Retrieve the header collection – in recent Aspose.PDF versions this is a Dictionary<string,string>
            var header = info.Header; // type: IDictionary<string, string>

            // Convert the header dictionary to a serializable dictionary (object values to keep any non‑string values)
            var dict = new Dictionary<string, object>();
            foreach (var kvp in header)
            {
                // Key is never null, but we guard against it for safety
                string key = kvp.Key ?? string.Empty;
                dict[key] = kvp.Value;
            }

            // Serialize dictionary to JSON and write to file
            string json = JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputJson, json);
        }

        Console.WriteLine($"Metadata exported to {outputJson}");
    }
}
