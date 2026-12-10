// Load A Pdf Extract Links From Page 11 And Create A Json File Mapping Number To Uris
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
        const string pdfPath = "input.pdf";
        const string jsonPath = "links_page11.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Ensure the document has at least 11 pages (1‑based indexing)
            if (doc.Pages.Count < 11)
            {
                Console.Error.WriteLine("The document has fewer than 11 pages.");
                return;
            }

            // Get page 11 (1‑based index)
            Page page = doc.Pages[11];

            // Dictionary to hold link number -> URI
            var linkMap = new Dictionary<int, string>();

            int linkIndex = 1;

            // Iterate over all annotations on the page and pick LinkAnnotation objects
            foreach (Annotation annotation in page.Annotations)
            {
                if (annotation is LinkAnnotation linkAnno && linkAnno.Action != null)
                {
                    // For external URL actions, use GoToURIAction (Aspose.Pdf.Annotations)
                    if (linkAnno.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                    {
                        linkMap[linkIndex++] = uriAction.URI;
                    }
                }
            }

            // Serialize the dictionary to JSON (indented for readability)
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(linkMap, jsonOptions);

            // Write JSON to file
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Extracted {linkMap.Count} link(s) from page 11 and saved to '{jsonPath}'.");
        }
    }
}
