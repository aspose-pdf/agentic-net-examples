// Replace Custom XMP Metadata in PDF
//
// Loads a PDF, finds all XMP metadata entries with the "custom:" prefix, replaces their values, and
// saves the result as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ReplacedCustomMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Access native XMP metadata via the Document.Metadata object
                Metadata metadata = doc.Metadata;

                // Find keys that start with the "custom:" prefix (case‑insensitive)
                List<string> keysToReplace = metadata.Keys
                    .Where(k => k.StartsWith("custom:", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                // Replace each custom entry with the new value
                foreach (string key in keysToReplace)
                {
                    // The Metadata class provides an indexer for get/set operations
                    metadata[key] = "NewValue"; // set the new value as required
                }

                // Save the updated PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Custom XMP entries replaced and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
