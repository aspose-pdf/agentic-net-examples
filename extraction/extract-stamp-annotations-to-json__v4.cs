// Extract Stamp Annotation Text from PDF to JSON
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
    // Simple DTO for JSON output
    private class StampInfo
    {
        public int PageNumber { get; set; }
        public string Text { get; set; }
    }

    static void Main()
    {
        const string inputPath = "FormE.pdf";
        const string outputPath = "FormE_allStamps.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        var stamps = new List<StampInfo>();

        // Document must be disposed via using
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all annotations on the page
                foreach (Annotation annot in page.Annotations)
                {
                    // Filter only StampAnnotation instances
                    if (annot is StampAnnotation stamp)
                    {
                        // StampAnnotation stores its text in the Contents property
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

        // Serialize the collected stamp data to JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(stamps, jsonOptions);

        // Write JSON to the output file
        File.WriteAllText(outputPath, json);

        Console.WriteLine($"Extracted {stamps.Count} stamp(s) to '{outputPath}'.");
    }
}