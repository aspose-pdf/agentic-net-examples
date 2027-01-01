// Export PDF Header Metadata to JSON
//
// Demonstrates how to load a PDF with PdfFileInfo, add custom header metadata entries, and
// serialize the complete header collection to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputJson = "AllCustomMeta.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF file information without loading the full document
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
        {
            // Add three custom metadata entries to the Header collection
            pdfInfo.Header["CustomKey1"] = "CustomValue1";
            pdfInfo.Header["CustomKey2"] = "CustomValue2";
            pdfInfo.Header["CustomKey3"] = "CustomValue3";

            // Convert the Header collection to a Dictionary<string, object> for JSON serialization
            var dict = new Dictionary<string, object>();
            // Header is now an IDictionary<string, string> (generic), so iterate with KeyValuePair
            foreach (KeyValuePair<string, string> entry in pdfInfo.Header)
            {
                // entry.Key is guaranteed to be a string; entry.Value may be null
                dict[entry.Key] = entry.Value;
            }

            // Serialize the dictionary to JSON with indentation for readability
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(dict, jsonOptions);

            // Write the JSON to the output file
            File.WriteAllText(outputJson, json);
        }

        Console.WriteLine($"Custom metadata exported to '{outputJson}'.");
    }
}
