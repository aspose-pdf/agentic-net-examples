// Extract Link Annotations from PDF Page to Markdown
//
// Loads a PDF, selects page 8, extracts all link annotations that contain external URI actions, and
// saves them as a markdown list of hyperlinks.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputMdPath = "links.md";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 8 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The document does not contain page 8.");
                return;
            }

            // Get page 8
            Page page = doc.Pages[8];

            // Collect only LinkAnnotation objects on this page
            List<string> markdownLines = new List<string>();
            foreach (Annotation annotation in page.Annotations)
            {
                // Filter by annotation type first (safer than relying on a cast alone)
                if (annotation.AnnotationType == AnnotationType.Link &&
                    annotation is LinkAnnotation link &&
                    link.Action is GoToURIAction uriAction)
                {
                    string uri = uriAction.URI;
                    markdownLines.Add($"- [{uri}]({uri})");
                }
            }

            // Save the markdown list to a .md file
            File.WriteAllLines(outputMdPath, markdownLines);
            Console.WriteLine($"Markdown file with links saved to '{outputMdPath}'.");
        }
    }
}
