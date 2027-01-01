// Add Custom Metadata to PDF Header and Export as JSON
//
// Demonstrates loading a PDF with Aspose.Pdf.Facades.PdfFileInfo, adding custom metadata entries to
// the document's Header hashtable, and exporting the header information to a JSON report.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for input PDF and output JSON report
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "CustomMetaReport.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load PDF file information using Aspose.Pdf.Facades.PdfFileInfo
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath);

        // Add three custom metadata entries to the Header hashtable
        // (Header is a Hashtable that can store arbitrary key/value pairs)
        pdfInfo.Header["CustomKey1"] = "CustomValue1";
        pdfInfo.Header["CustomKey2"] = "CustomValue2";
        pdfInfo.Header["CustomKey3"] = "CustomValue3";

        // Convert the Hashtable to a Dictionary<string, string> for JSON serialization
        Dictionary<string, string> headerDict = pdfInfo.Header
            .Cast<DictionaryEntry>()
            .ToDictionary(
                entry => entry.Key?.ToString() ?? string.Empty,
                entry => entry.Value?.ToString() ?? string.Empty);

        // Serialize the dictionary to JSON with indentation for readability
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(headerDict, jsonOptions);

        // Write the JSON report to the specified file
        File.WriteAllText(outputJsonPath, json);

        Console.WriteLine($"Custom metadata added and header exported to '{outputJsonPath}'.");
    }
}