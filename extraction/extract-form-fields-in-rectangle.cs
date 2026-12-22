// Extract Form Field Names and Values Within a Specified Rectangle
//
// The example loads a PDF, defines a target rectangle, and extracts the full names and values of
// all form fields whose rectangles overlap the target area, outputting the results as JSON.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Text; // required for form field types
using Aspose.Pdf.Forms; // <-- added for Field and concrete form types

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "fields_report.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Define the custom rectangle (coordinates in points)
        // Lower‑left X, Lower‑left Y, Upper‑right X, Upper‑right Y
        Aspose.Pdf.Rectangle targetRect = new Aspose.Pdf.Rectangle(100, 200, 400, 600);

        // List to hold the result objects
        var fieldInfos = new List<object>();

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Iterate over all form fields in the document
            foreach (Field field in doc.Form) // Field now resolves from Aspose.Pdf.Forms
            {
                // Each field has a Rect property defining its location
                Aspose.Pdf.Rectangle fieldRect = field.Rect;

                // Simple overlap test between the field rectangle and the target rectangle
                bool overlaps =
                    targetRect.LLX <= fieldRect.URX && targetRect.URX >= fieldRect.LLX &&
                    targetRect.LLY <= fieldRect.URY && targetRect.URY >= fieldRect.LLY;

                if (overlaps)
                {
                    // FullName is the hierarchical name of the field
                    // Value may be null for non‑text fields, so use ToString() safely
                    string value = field.Value?.ToString() ?? string.Empty;

                    fieldInfos.Add(new
                    {
                        FullName = field.FullName,
                        Value = value
                    });
                }
            }
        }

        // Serialize the list to pretty‑printed JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(fieldInfos, jsonOptions);

        // Write JSON to the output file
        File.WriteAllText(outputJsonPath, json);

        Console.WriteLine($"JSON report written to '{outputJsonPath}'.");
    }
}
