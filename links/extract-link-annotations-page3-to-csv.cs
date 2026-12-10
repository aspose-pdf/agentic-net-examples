// Extract Link URLs from Page 3 to CSV
//
// Loads a PDF, selects page 3, extracts all LinkAnnotation URLs (GoToURIAction) and writes them to
// a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "links_page3.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            const int targetPageNumber = 3;
            if (targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[targetPageNumber];

            // Retrieve only LinkAnnotation objects on the page via LINQ
            IList<LinkAnnotation> linkAnnotations = page.Annotations
                                                       .OfType<LinkAnnotation>()
                                                       .ToList();

            List<string> urls = new List<string>();

            foreach (LinkAnnotation link in linkAnnotations)
            {
                // The Action may be a GoToURIAction for external URLs
                if (link.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                {
                    urls.Add(uriAction.URI);
                }
            }

            // Write URLs to CSV
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                writer.WriteLine("URL"); // header
                foreach (string url in urls)
                {
                    // Escape double quotes by doubling them, wrap in quotes if needed
                    string escaped = url.Contains(",") || url.Contains("\"")
                        ? $"\"{url.Replace("\"", "\"\"")}\""
                        : url;
                    writer.WriteLine(escaped);
                }
            }

            Console.WriteLine($"Extracted {urls.Count} link URLs from page {targetPageNumber} to '{outputCsvPath}'.");
        }
    }
}
