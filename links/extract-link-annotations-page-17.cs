// Extract Link Annotations from PDF Page to JSON
//
// Loads a PDF, extracts all external link annotations on page 17, and writes their URIs and
// rectangle coordinates to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

namespace PdfLinkExtractor
{
    // DTO for rectangle coordinates
    public class RectangleDto
    {
        public double Llx { get; set; }
        public double Lly { get; set; }
        public double Urx { get; set; }
        public double Ury { get; set; }
    }

    // DTO for link annotation data (properties made nullable to satisfy non‑nullable warnings)
    public class LinkInfo
    {
        public string? Uri { get; set; }
        public RectangleDto? Rectangle { get; set; }
    }

    class Program
    {
        static void Main()
        {
            const string inputPdfPath = "input.pdf";
            const string outputJsonPath = "links_page17.json";

            if (!File.Exists(inputPdfPath))
            {
                Console.Error.WriteLine($"File not found: {inputPdfPath}");
                return;
            }

            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // Ensure the document has at least 17 pages (1‑based indexing)
                if (doc.Pages.Count < 17)
                {
                    Console.Error.WriteLine("The document does not contain page 17.");
                    return;
                }

                // Page 17 (Aspose.Pdf uses 1‑based page indexing)
                Page page = doc.Pages[17];

                var links = new List<LinkInfo>();

                // Iterate over all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // Filter only LinkAnnotation objects
                    if (annotation is LinkAnnotation linkAnno)
                    {
                        // Retrieve a GoToURIAction (the correct type for external URLs)
                        if (linkAnno.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                        {
                            // Annotation rectangle (Aspose.Pdf.Rectangle)
                            Aspose.Pdf.Rectangle rect = linkAnno.Rect;

                            var rectDto = new RectangleDto
                            {
                                Llx = rect.LLX,
                                Lly = rect.LLY,
                                Urx = rect.URX,
                                Ury = rect.URY
                            };

                            links.Add(new LinkInfo
                            {
                                Uri = uriAction.URI,
                                Rectangle = rectDto
                            });
                        }
                    }
                }

                // Serialize the list to JSON with indentation
                var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(links, jsonOptions);

                // Write JSON to file
                File.WriteAllText(outputJsonPath, json);
                Console.WriteLine($"Extracted {links.Count} link(s) from page 17 to '{outputJsonPath}'.");
            }
        }
    }
}
