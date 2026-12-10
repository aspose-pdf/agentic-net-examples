// Export PDF Document Metadata to JSON
//
// Loads a PDF file with Aspose.Pdf, extracts all standard and custom document information fields,
// and writes them to a formatted JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Metadata.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Access document information
                DocumentInfo info = doc.Info;

                // Prepare a dictionary to hold all metadata fields
                var metadata = new Dictionary<string, object>();

                // Standard metadata properties
                metadata["Author"] = info.Author;
                metadata["Creator"] = info.Creator;
                metadata["Keywords"] = info.Keywords;
                metadata["Producer"] = info.Producer;
                metadata["Subject"] = info.Subject;
                metadata["Title"] = info.Title;
                metadata["CreationDate"] = info.CreationDate.ToString("o");
                metadata["ModDate"] = info.ModDate.ToString("o");

                // Custom metadata (any entries that are not part of the standard set)
                var standardKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "Author", "Creator", "Keywords", "Producer", "Subject", "Title", "CreationDate", "ModDate"
                };

                // DocumentInfo implements IDictionary<string,string> – iterate over it
                if (info is IDictionary<string, string> infoDict)
                {
                    foreach (var kvp in infoDict)
                    {
                        if (!standardKeys.Contains(kvp.Key) && !string.IsNullOrEmpty(kvp.Value))
                        {
                            metadata[kvp.Key] = kvp.Value;
                        }
                    }
                }

                // Serialize to JSON with indentation
                string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON to file
                File.WriteAllText(outputPath, json);
                Console.WriteLine($"Metadata exported to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
