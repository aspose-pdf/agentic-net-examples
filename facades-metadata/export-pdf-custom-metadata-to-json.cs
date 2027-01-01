// Export PDF Custom Header Metadata to JSON
//
// Demonstrates how to load a PDF with PdfFileInfo, read all custom metadata from the Header
// dictionary, and export it to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "CustomMetadata.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load PDF information using the Facades API
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath);

        // The Header property is a Dictionary<string,string> containing document metadata
        var header = pdfInfo.Header; // type is Dictionary<string,string>

        // Prepare a dictionary to hold the metadata for JSON serialization
        var metadata = new Dictionary<string, string>();

        foreach (var entry in header)
        {
            // Keys and values are strings; store them directly.
            // Guard against nulls just in case.
            string key = entry.Key ?? string.Empty;
            string value = entry.Value ?? string.Empty;
            metadata[key] = value;
        }

        // Serialize the dictionary to JSON with indentation for readability
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(metadata, jsonOptions);

        // Write JSON to the output file
        File.WriteAllText(outputJsonPath, json);

        Console.WriteLine($"Custom metadata exported to '{outputJsonPath}'.");
    }
}
