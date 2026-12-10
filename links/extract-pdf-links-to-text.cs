// Extract Hyperlink URIs from PDF Pages
//
// Loads a PDF, scans the first three pages for link annotations, extracts their target URIs, and
// writes the URLs to a text file.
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
        const string inputPdf = "input.pdf";
        const string outputTxt = "links.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        var links = new List<string>();

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Iterate pages 1 through 3 (or up to the actual page count)
            int maxPage = Math.Min(3, doc.Pages.Count);
            for (int i = 1; i <= maxPage; i++)
            {
                Page page = doc.Pages[i];

                // Examine each annotation on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // Process only link annotations
                    if (annotation is LinkAnnotation linkAnno)
                    {
                        // The link's action may be a GoToURIAction containing the URI
                        if (linkAnno.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                        {
                            links.Add(uriAction.URI);
                        }
                    }
                }
            }
        }

        // Write all extracted URIs to a text file, one per line
        File.WriteAllLines(outputTxt, links);
        Console.WriteLine($"Extracted {links.Count} link(s) to '{outputTxt}'.");
    }
}
