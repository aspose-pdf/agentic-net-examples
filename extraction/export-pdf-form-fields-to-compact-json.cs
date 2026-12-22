// Export PDF Form Fields to Compact JSON
//
// Demonstrates how to load a PDF document with Aspose.Pdf and export all its form fields to a
// compact (non‑indented) JSON file using ExportToJson.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputJson = "fields.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF document and export its form fields to a compact JSON file.
        using (var doc = new Document(inputPdf))
        using (var jsonStream = new FileStream(outputJson, FileMode.Create, FileAccess.Write))
        {
            // Export all form fields. ExportToJson writes compact JSON by default (no indentation).
            doc.Form.ExportToJson(jsonStream);
        }

        Console.WriteLine($"Form fields exported to '{outputJson}'.");
    }
}
