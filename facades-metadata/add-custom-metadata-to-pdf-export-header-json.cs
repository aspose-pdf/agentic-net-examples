// Export PDF Custom Metadata to JSON
//
// Loads a PDF with PdfFileInfo, adds a custom metadata entry, and writes the PDF header metadata to
// a formatted JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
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

        // Load PDF file information using the Facades API
        var fileInfo = new PdfFileInfo();
        fileInfo.BindPdf(inputPath);

        // Add custom metadata entry
        fileInfo.SetMetaInfo("ProjectID", "12345");

        // Retrieve the metadata dictionary (Header returns Dictionary<string,string>)
        var headerDict = fileInfo.Header ?? new Dictionary<string, string>();

        // Convert to a dictionary suitable for JSON serialization (object values)
        var jsonDict = new Dictionary<string, object>();
        foreach (var kvp in headerDict)
        {
            jsonDict[kvp.Key] = kvp.Value;
        }

        // Serialize the dictionary to formatted JSON
        string json = JsonSerializer.Serialize(jsonDict, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON to the output file
        File.WriteAllText(outputJson, json);

        Console.WriteLine($"Metadata exported to {outputJson}");
    }
}