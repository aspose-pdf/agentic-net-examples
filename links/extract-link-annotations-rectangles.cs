// Extract Link Annotations and Their Rectangles from PDF
//
// The example opens a PDF, iterates through each page, finds LinkAnnotation objects, extracts their
// rectangle coordinates, and writes the data to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    // Simple DTO for JSON output
    private class LinkInfo
    {
        public int PageNumber { get; set; }
        public double LowerLeftX { get; set; }
        public double LowerLeftY { get; set; }
        public double UpperRightX { get; set; }
        public double UpperRightY { get; set; }
    }

    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputJsonPath = "links.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure Document is disposed deterministically
        using (Document doc = new Document(inputPdfPath))
        {
            var links = new List<LinkInfo>();

            // Pages are 1‑based in Aspose.Pdf
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];

                // Iterate over all annotations on the page
                foreach (Annotation annot in page.Annotations)
                {
                    // Filter only LinkAnnotation objects
                    if (annot is LinkAnnotation linkAnnot)
                    {
                        // Fully qualified Rectangle to avoid ambiguity
                        Aspose.Pdf.Rectangle rect = linkAnnot.Rect;

                        links.Add(new LinkInfo
                        {
                            PageNumber   = pageIndex,
                            LowerLeftX   = rect.LLX,
                            LowerLeftY   = rect.LLY,
                            UpperRightX  = rect.URX,
                            UpperRightY  = rect.URY
                        });
                    }
                }
            }

            // Serialize the list to JSON with indentation for readability
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(links, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"Extracted {links.Count} link annotations to '{outputJsonPath}'.");
        }
    }
}