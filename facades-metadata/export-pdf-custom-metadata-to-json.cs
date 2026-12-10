// Export PDF Custom Metadata to JSON
//
// Loads a PDF using Aspose.Pdf.Facades.PdfFileInfo, extracts all custom metadata from the Header
// dictionary, and writes the data to a formatted JSON file.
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
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "CustomMetadata.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath))
            {
                // Header is a Dictionary<string,string> that holds all metadata entries
                var header = pdfInfo.Header; // type is Dictionary<string,string>

                // Convert the Dictionary to a dictionary suitable for JSON serialization
                var metadata = new Dictionary<string, object>();
                if (header != null)
                {
                    foreach (KeyValuePair<string, string> kvp in header)
                    {
                        // Preserve the original string value (or null if missing)
                        metadata[kvp.Key] = kvp.Value ?? string.Empty;
                    }
                }

                // Serialize the dictionary to formatted JSON
                string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                // Write JSON to the output file
                File.WriteAllText(outputJsonPath, json);
                Console.WriteLine($"Custom metadata exported to '{outputJsonPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
