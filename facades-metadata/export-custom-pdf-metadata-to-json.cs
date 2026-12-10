// Export Custom PDF Metadata to JSON
//
// Loads a PDF, registers a custom XMP namespace, adds several custom metadata entries, extracts
// those entries, and writes them to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "AllCustomPairs.json";
        const string customNsPrefix = "custom";
        const string customNsUri = "http://example.com/custom/";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF file information using PdfXmpMetadata (XMP API)
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPdfPath);

        // Register a custom namespace for our metadata entries
        xmp.RegisterNamespaceURI(customNsPrefix, customNsUri);

        // Set multiple custom metadata entries (key format: "prefix:Name")
        xmp.Add($"{customNsPrefix}:Project", new XmpValue("AsposeDemo"));
        xmp.Add($"{customNsPrefix}:Author", new XmpValue("John Doe"));
        xmp.Add($"{customNsPrefix}:Reviewed", new XmpValue(DateTime.UtcNow.ToString("o")));
        xmp.Add($"{customNsPrefix}:Version", new XmpValue("1.0.3"));

        // Retrieve all custom metadata pairs (filter by our namespace prefix)
        var customPairs = new Dictionary<string, string>();
        foreach (string key in xmp.Keys)
        {
            if (key.StartsWith(customNsPrefix + ":"))
            {
                if (xmp.TryGetValue(key, out XmpValue value))
                {
                    // Strip the prefix for a cleaner JSON output
                    string shortKey = key.Substring(customNsPrefix.Length + 1);
                    customPairs[shortKey] = value.ToStringValue();
                }
            }
        }

        // Serialize the dictionary to JSON and write to file
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(customPairs, jsonOptions);
        File.WriteAllText(outputJsonPath, json);

        // Clean up
        xmp.Close();

        Console.WriteLine($"Custom metadata exported to '{outputJsonPath}'.");
    }
}
