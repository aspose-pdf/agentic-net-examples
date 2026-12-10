// Extract PDF Link Annotations to Markdown
//
// Loads a PDF, extracts all link annotations on each page, and generates a markdown file with a
// heading per page and a list of the links.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Core annotation types

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputMdPath = "links.md";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // StringBuilder to accumulate markdown content
        StringBuilder markdown = new StringBuilder();

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
            for (int pageIndex = 1; pageIndex <= pdfDoc.Pages.Count; pageIndex++)
            {
                Page page = pdfDoc.Pages[pageIndex];

                // Collect link annotations on the current page
                var linkAnnotations = new System.Collections.Generic.List<LinkAnnotation>();
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is LinkAnnotation linkAnnot)
                    {
                        linkAnnotations.Add(linkAnnot);
                    }
                }

                // If there are no links on this page, skip adding a heading
                if (linkAnnotations.Count == 0)
                    continue;

                // Add a markdown heading for the page
                markdown.AppendLine($"## Page {pageIndex}");
                markdown.AppendLine();

                // List each link
                foreach (LinkAnnotation link in linkAnnotations)
                {
                    // Use the annotation's Contents as the display text; fall back to a generic label
                    string linkText = !string.IsNullOrEmpty(link.Contents) ? link.Contents : "Link";

                    string uri = string.Empty;

                    // External URL – use GoToURIAction (the correct class name)
                    if (link.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                    {
                        uri = uriAction.URI;
                    }
                    // Internal destination – represent as a simple fragment placeholder
                    else if (link.Action is GoToAction)
                    {
                        uri = "#internal"; // placeholder for internal links
                    }

                    // Output markdown line
                    if (!string.IsNullOrEmpty(uri))
                    {
                        markdown.AppendLine($"- [{linkText}]({uri})");
                    }
                    else
                    {
                        markdown.AppendLine($"- {linkText}");
                    }
                }

                markdown.AppendLine(); // Add an empty line after each page section
            }
        }

        // Write the markdown content to the output file
        try
        {
            File.WriteAllText(outputMdPath, markdown.ToString(), Encoding.UTF8);
            Console.WriteLine($"Markdown file created: {outputMdPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write markdown file: {ex.Message}");
        }
    }
}
