// Extract Hyperlink Annotations from First PDF Page
//
// Loads a PDF, selects all LinkAnnotation objects on page 1, and writes their rectangle coordinates
// (llx, lly, urx, ury) to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "hyperlinks_page1.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based
            Page page = doc.Pages[1];

            // Filter only LinkAnnotation objects on the page (hyperlinks)
            var linkAnnotations = page.Annotations
                                      .Where(a => a is LinkAnnotation)
                                      .Cast<LinkAnnotation>();

            // Prepare a list to hold rectangle coordinates
            var rectList = new List<Dictionary<string, double>>();

            foreach (var link in linkAnnotations)
            {
                // The rectangle that defines the annotation bounds
                Aspose.Pdf.Rectangle rect = link.Rect;

                // Store lower‑left (llx, lly) and upper‑right (urx, ury) coordinates
                var rectInfo = new Dictionary<string, double>
                {
                    { "llx", rect.LLX },
                    { "lly", rect.LLY },
                    { "urx", rect.URX },
                    { "ury", rect.URY }
                };
                rectList.Add(rectInfo);
            }

            // Serialize the list of rectangles to JSON
            string json = JsonSerializer.Serialize(rectList, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Extracted {rectList.Count} hyperlink annotation(s) from page 1 to '{outputPath}'.");
        }
    }
}
