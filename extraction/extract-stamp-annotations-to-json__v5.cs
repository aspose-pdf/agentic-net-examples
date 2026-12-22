// Extract Text from Stamp Annotations in a PDF
//
// Loads a PDF, iterates through each page, extracts the visible text (Contents) from all
// StampAnnotation objects, and saves the combined results as a JSON file.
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
        const string inputPath = "FormF.pdf";
        const string outputPath = "FormF_allStamps.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Collect text from all StampAnnotations
        var stampTexts = new List<string>();

        // Document must be wrapped in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all annotations on the page
                foreach (var annotation in page.Annotations)
                {
                    // Use fully qualified type name to avoid ambiguity
                    if (annotation is Aspose.Pdf.Annotations.StampAnnotation stamp)
                    {
                        // StampAnnotation does not expose a 'Text' property; its visible text is stored in 'Contents'.
                        // Use empty string if the property is null.
                        string text = stamp.Contents ?? string.Empty;
                        stampTexts.Add(text);
                    }
                }
            }
        }

        // Serialize the collected texts to JSON (indented for readability)
        string json = JsonSerializer.Serialize(stampTexts, new JsonSerializerOptions { WriteIndented = true });

        // Write JSON to the output file
        File.WriteAllText(outputPath, json);

        Console.WriteLine($"Extracted {stampTexts.Count} stamp texts to '{outputPath}'.");
    }
}
