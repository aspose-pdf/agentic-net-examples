// Extract and Report Duplicate Link URIs from PDF
//
// Loads a PDF, scans all pages for link annotations, counts each URI case‑insensitively, and writes
// a plain‑text report of any URIs that appear more than once.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Actions such as GoToURIAction live here

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "duplicate_uris_report.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Dictionary to count occurrences of each URI (case‑insensitive)
        var uriCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // We're interested only in link annotations
                    if (annotation is LinkAnnotation linkAnno)
                    {
                        // The action of a link can be a GoToURIAction (web link)
                        if (linkAnno.Action is GoToURIAction uriAction)
                        {
                            string uri = uriAction.URI;
                            if (!string.IsNullOrEmpty(uri))
                            {
                                if (uriCounts.ContainsKey(uri))
                                    uriCounts[uri]++;
                                else
                                    uriCounts[uri] = 1;
                            }
                        }
                    }
                }
            }
        }

        // Prepare the report of duplicate URIs (count > 1)
        using (StreamWriter writer = new StreamWriter(reportPath))
        {
            writer.WriteLine("Duplicate URI Report");
            writer.WriteLine("====================");
            bool anyDuplicates = false;

            foreach (var kvp in uriCounts)
            {
                if (kvp.Value > 1)
                {
                    anyDuplicates = true;
                    writer.WriteLine($"{kvp.Key} - {kvp.Value} occurrences");
                }
            }

            if (!anyDuplicates)
                writer.WriteLine("No duplicate URIs found.");
        }

        Console.WriteLine($"Report written to '{reportPath}'.");
    }
}
