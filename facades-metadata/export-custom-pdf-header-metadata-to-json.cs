// Export Custom PDF Header Metadata to JSON
//
// Demonstrates loading a PDF with PdfFileInfo, adding custom header metadata entries, and exporting
// the complete header dictionary to a formatted JSON file.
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
        const string inputPdf = "input.pdf";
        const string outputJson = "AllCustomMeta.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF information using PdfFileInfo (Facades API)
        var pdfInfo = new PdfFileInfo(inputPdf);

        // Add three custom metadata entries to the Header dictionary
        pdfInfo.Header["CustomKey1"] = "CustomValue1";
        pdfInfo.Header["CustomKey2"] = "CustomValue2";
        pdfInfo.Header["CustomKey3"] = "CustomValue3";

        // Convert the header dictionary to a serializable Dictionary<string, object>
        var headerDict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        if (pdfInfo.Header != null)
        {
            // In recent Aspose.Pdf versions Header implements IDictionary<string,string>
            foreach (KeyValuePair<string, string> kvp in pdfInfo.Header)
            {
                headerDict[kvp.Key] = kvp.Value;
            }
        }

        // Serialize the dictionary to formatted JSON
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(headerDict, jsonOptions);

        // Write JSON to file
        File.WriteAllText(outputJson, json);

        Console.WriteLine($"Custom metadata exported to '{outputJson}'.");
    }
}
