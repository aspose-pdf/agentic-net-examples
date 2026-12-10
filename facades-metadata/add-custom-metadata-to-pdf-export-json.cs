// Add Custom Metadata to PDF and Export as JSON
//
// Demonstrates loading a PDF with PdfFileInfo, adding custom metadata entries to the Header
// hashtable, saving the changes, and exporting the metadata to a formatted JSON report.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string jsonReportPath = "CustomMetaReport.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load PDF file information using the Facades API.
        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath))
        {
            // Add three custom metadata entries to the Header hashtable.
            pdfInfo.Header["CustomKey1"] = "CustomValue1";
            pdfInfo.Header["CustomKey2"] = "CustomValue2";
            pdfInfo.Header["CustomKey3"] = "CustomValue3";

            // Persist the changes back to the PDF file.
            // PdfFileInfo.Save requires an output path; using the same path overwrites the original file.
            pdfInfo.Save(inputPdfPath);

            // Convert the Header hashtable to a serializable dictionary.
            var headerDict = new Dictionary<string, object>();
            foreach (var keyObj in pdfInfo.Header.Keys)
            {
                string key = keyObj?.ToString() ?? string.Empty;
                object value = pdfInfo.Header[keyObj];
                headerDict[key] = value;
            }

            // Serialize the dictionary to formatted JSON.
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(headerDict, jsonOptions);

            // Write the JSON report to the specified file.
            File.WriteAllText(jsonReportPath, json);
        }

        Console.WriteLine($"Custom metadata added and exported to '{jsonReportPath}'.");
    }
}
