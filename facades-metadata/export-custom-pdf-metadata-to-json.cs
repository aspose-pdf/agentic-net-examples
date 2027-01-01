// Export PDF Custom Metadata to JSON
//
// Loads a PDF, adds built‑in and custom metadata entries, collects all metadata pairs, and writes
// them to a pretty‑printed JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputJson = "AllCustomPairs.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document
        using var doc = new Document(inputPdf);

        // Set built‑in and custom metadata entries
        doc.Info.Author = "John Doe";                     // built‑in property
        doc.Info["Project"] = "Accessibility";            // custom property via indexer
        doc.Info["Version"] = "1.0";                      // custom property via indexer

        // Gather all metadata (built‑in Author + custom properties) into a dictionary
        var allPairs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Author", doc.Info.Author }
        };

        // DocumentInfo implements IDictionary<string,string> – enumerate its keys
        foreach (var key in doc.Info.Keys)
        {
            // Skip the built‑in Author that we already added
            if (string.Equals(key, "Author", StringComparison.OrdinalIgnoreCase))
                continue;

            var value = doc.Info[key];
            if (value != null)
                allPairs[key] = value;
        }

        // Export the dictionary to a pretty‑printed JSON file
        var json = JsonSerializer.Serialize(allPairs, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(outputJson, json);

        Console.WriteLine($"Custom metadata exported to '{outputJson}'.");
    }
}