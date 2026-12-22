// Extract Stamp Annotations from PDF to JSON
//
// Loads a PDF, iterates through each page, extracts the text of all StampAnnotation objects, and
// writes the combined results to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "FormG.pdf";
        const string outputPath = "FormG_allStamps.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // List to hold extracted stamp annotation data
        var stamps = new List<StampInfo>();

        // Load the PDF and ensure proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate annotations on the page
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is StampAnnotation stamp)
                    {
                        // Extract the text content of the stamp annotation
                        string text = stamp.Contents ?? string.Empty;

                        stamps.Add(new StampInfo
                        {
                            PageNumber = i,
                            Text = text
                        });
                    }
                }
            }
        }

        // Serialize the collected data to JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(stamps, jsonOptions);

        // Write JSON to output file
        File.WriteAllText(outputPath, json);

        Console.WriteLine($"Extracted {stamps.Count} stamp annotations to '{outputPath}'.");
    }

    // Simple DTO for JSON serialization
    private class StampInfo
    {
        public int PageNumber { get; set; }
        public string Text { get; set; }
    }
}