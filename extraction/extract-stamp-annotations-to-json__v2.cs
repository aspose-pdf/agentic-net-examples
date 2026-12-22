// Extract Stamp Annotations Text from PDF to JSON
//
// Loads a PDF, iterates through each page, extracts the text of every StampAnnotation, and writes
// the combined results to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "FormC.pdf";
        const string outputPath = "FormC_allStamps.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        var stampInfos = new List<StampInfo>();

        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is StampAnnotation stamp)
                    {
                        // Extract the text content of the stamp annotation
                        string text = stamp.Contents ?? string.Empty;
                        stampInfos.Add(new StampInfo { PageNumber = i, Text = text });
                    }
                }
            }
        }

        // Serialize the collected data to JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(stampInfos, jsonOptions);
        File.WriteAllText(outputPath, json);
        Console.WriteLine($"Extracted {stampInfos.Count} stamp annotations to {outputPath}");
    }

    // DTO for JSON output
    private class StampInfo
    {
        public int PageNumber { get; set; }
        public string Text { get; set; }
    }
}