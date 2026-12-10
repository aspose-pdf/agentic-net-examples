// Extract External Links from a Specific PDF Page
//
// Loads a PDF, selects page 24, extracts all external URI links from link annotations, and outputs
// them as a JSON array with the link and page number.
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
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 24 exists (pages are 1‑based)
            if (doc.Pages.Count < 24)
            {
                Console.Error.WriteLine("The document contains fewer than 24 pages.");
                return;
            }

            // Retrieve page 24
            Page page = doc.Pages[24];

            // Collect link information
            var linkInfos = new List<object>();

            foreach (Annotation annotation in page.Annotations)
            {
                if (annotation is LinkAnnotation link)
                {
                    // External URI links are represented by GoToURIAction
                    if (link.Action is GoToURIAction goToUri && !string.IsNullOrEmpty(goToUri.URI))
                    {
                        linkInfos.Add(new { URI = goToUri.URI, page = 24 });
                    }
                }
            }

            // Serialize the list to JSON and output
            string json = JsonSerializer.Serialize(linkInfos, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine(json);
        }
    }
}
