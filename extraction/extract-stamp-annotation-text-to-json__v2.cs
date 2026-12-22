// Load FormA.pdf, iterate pages, extract text from each StampAnnotation, and save combined output
// to FormA_allStamps.json.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string inputPath = "FormA.pdf";
        const string outputPath = "FormA_allStamps.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        var stamps = new List<StampInfo>();

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                if (page.Annotations != null && page.Annotations.Count > 0)
                {
                    foreach (Annotation annot in page.Annotations)
                    {
                        if (annot is StampAnnotation stamp)
                        {
                            // Prefer Contents; fall back to Title
                            string text = stamp.Contents ?? stamp.Title ?? string.Empty;
                            stamps.Add(new StampInfo { PageNumber = i, Text = text });
                        }
                    }
                }
            }
        }

        // Serialize the collected data to JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(stamps, jsonOptions);
        File.WriteAllText(outputPath, json);

        Console.WriteLine($"Extracted {stamps.Count} stamp annotations to '{outputPath}'.");
    }

    // DTO for JSON output
    private class StampInfo
    {
        public int PageNumber { get; set; }
        public string Text { get; set; }
    }
}