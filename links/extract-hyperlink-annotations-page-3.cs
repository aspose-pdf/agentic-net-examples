// Extract Hyperlink Annotations from PDF Page 3
//
// Loads a PDF, checks for a third page, extracts all hyperlink (LinkAnnotation) rectangles and
// their target URLs, and writes the data to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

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
        const string inputPath = "input.pdf";
        const string outputJson = "hyperlinks_page3.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        var links = new List<LinkInfo>();

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 3 exists (pages are 1‑based)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("Document has less than 3 pages.");
                return;
            }

            Page page = doc.Pages[3];

            // Iterate over annotations on page 3
            foreach (Annotation annotation in page.Annotations)
            {
                // Hyperlinks are represented by LinkAnnotation with a GoToURIAction
                if (annotation is LinkAnnotation linkAnno && linkAnno.Action is GoToURIAction uriAction)
                {
                    // Use fully qualified Rectangle to avoid ambiguity
                    Aspose.Pdf.Rectangle rect = linkAnno.Rect;

                    links.Add(new LinkInfo
                    {
                        LowerLeftX = rect.LLX,
                        LowerLeftY = rect.LLY,
                        UpperRightX = rect.URX,
                        UpperRightY = rect.URY,
                        Url = uriAction.URI
                    });
                }
            }
        }

        // Serialize the collected hyperlink data to JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(links, jsonOptions);
        File.WriteAllText(outputJson, json);

        Console.WriteLine($"Extracted {links.Count} hyperlink(s) from page 3 to {outputJson}");
    }

    // DTO for JSON output
    private class LinkInfo
    {
        public double LowerLeftX { get; set; }
        public double LowerLeftY { get; set; }
        public double UpperRightX { get; set; }
        public double UpperRightY { get; set; }
        public string Url { get; set; }
    }
}