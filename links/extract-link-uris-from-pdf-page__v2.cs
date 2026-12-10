// Extract and Sort Link Annotation URIs from PDF Page
//
// Loads a PDF, retrieves all LinkAnnotation objects on page 14, extracts their target URIs, sorts
// them alphabetically, and writes the list to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "uris.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify that page 14 exists (pages are 1‑based)
                if (doc.Pages.Count < 14)
                {
                    Console.Error.WriteLine("Document has fewer than 14 pages.");
                    return;
                }

                Page page = doc.Pages[14];
                List<string> uris = new List<string>();

                // Iterate over all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // Filter only LinkAnnotation objects
                    if (annotation is LinkAnnotation link)
                    {
                        // Extract the URI if the action is a GoToURIAction
                        if (link.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                        {
                            uris.Add(uriAction.URI);
                        }
                    }
                }

                // Sort URIs alphabetically (case‑insensitive)
                uris.Sort(StringComparer.OrdinalIgnoreCase);

                // Write the sorted list to a text file
                File.WriteAllLines(outputPath, uris);
                Console.WriteLine($"Extracted {uris.Count} URIs to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
