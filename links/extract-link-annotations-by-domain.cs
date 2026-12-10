// Extract and Group PDF Link Annotations by Domain
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting LinkAnnotation URIs from a specific page,
// grouping them by their domain, and writing a text report.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "link_report.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 9 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document has fewer than 9 pages.");
                return;
            }

            // Get page 9
            Page page9 = doc.Pages[9];

            // Collect all URIs from LinkAnnotation objects on page 9
            List<Uri> linkUris = new List<Uri>();

            foreach (Annotation annotation in page9.Annotations)
            {
                // Filter only LinkAnnotation instances
                if (annotation is LinkAnnotation linkAnno)
                {
                    // The action of a link can be of various types; we are interested in GoToURIAction
                    if (linkAnno.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                    {
                        try
                        {
                            // Uri constructor validates the format
                            linkUris.Add(new Uri(uriAction.URI));
                        }
                        catch (UriFormatException)
                        {
                            // Skip malformed URIs
                        }
                    }
                }
            }

            // Group URIs by their domain (host) using LINQ
            var linksByDomain = linkUris
                .GroupBy(u => u.Host, StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key);

            // Write the report to a text file
            using (StreamWriter writer = new StreamWriter(reportPath))
            {
                writer.WriteLine($"Link report for page 9 of '{Path.GetFileName(inputPdfPath)}'");
                writer.WriteLine(new string('=', 60));
                foreach (var group in linksByDomain)
                {
                    writer.WriteLine($"Domain: {group.Key} (Count: {group.Count()})");
                    foreach (Uri uri in group)
                    {
                        writer.WriteLine($"  {uri}");
                    }
                    writer.WriteLine(); // blank line between domains
                }
            }

            Console.WriteLine($"Report generated: {reportPath}");
        }
    }
}
