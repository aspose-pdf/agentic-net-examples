// Extract Link URIs from a Specific PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, accessing page 25, extracting the URIs of
// LinkAnnotation objects, and writing them to a text file.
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
        const string pdfPath = "input.pdf";
        const string outputPath = "links_page25.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        var uris = new List<string>();

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Verify that page 25 exists (pages are 1‑based)
            if (doc.Pages.Count < 25)
            {
                Console.Error.WriteLine("The PDF contains fewer than 25 pages.");
                return;
            }

            // Get page 25
            Page page = doc.Pages[25];

            // Iterate over all annotations on the page
            foreach (Annotation annot in page.Annotations)
            {
                // Process only LinkAnnotation objects
                if (annot is LinkAnnotation link)
                {
                    // Extract the URI if the action is a GoToURIAction
                    if (link.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                    {
                        uris.Add(uriAction.URI);
                    }
                }
            }
        }

        // Write the collected URIs to a text file, one per line
        try
        {
            File.WriteAllLines(outputPath, uris);
            Console.WriteLine($"Extracted {uris.Count} link(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}
