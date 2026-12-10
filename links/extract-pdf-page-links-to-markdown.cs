// Extract Hyperlinks from PDF Page to Markdown
//
// Loads a PDF, extracts hyperlink destinations and their displayed text from page six, and writes
// them as a markdown list.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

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

        // Load the PDF inside a using block (document-disposal-with-using rule)
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least six pages (page-indexing-one-based rule)
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document has fewer than 6 pages.");
                return;
            }

            // Get page six (1‑based indexing)
            Page pageSix = doc.Pages[6];

            // Prepare the markdown file for writing
            using (StreamWriter writer = new StreamWriter(outputMdPath, false))
            {
                writer.WriteLine("# Hyperlinks on Page 6");
                writer.WriteLine();

                // Iterate over all annotations on the page
                foreach (Annotation annotation in pageSix.Annotations)
                {
                    // Process only link annotations
                    if (annotation is LinkAnnotation link)
                    {
                        string destination = string.Empty;

                        // Determine the link destination
                        if (link.Action is GoToURIAction uriAction)
                        {
                            destination = uriAction.URI;
                        }
                        else if (link.Action is GoToAction goToAction && goToAction.Destination != null)
                        {
                            // Internal link – resolve the concrete destination type to obtain the page number
                            int targetPage = -1;
                            if (goToAction.Destination is XYZExplicitDestination xyz)
                                targetPage = xyz.PageNumber;
                            else if (goToAction.Destination is FitExplicitDestination fit)
                                targetPage = fit.PageNumber;
                            else if (goToAction.Destination is FitHExplicitDestination fith)
                                targetPage = fith.PageNumber;
                            else if (goToAction.Destination is FitVExplicitDestination fitv)
                                targetPage = fitv.PageNumber;
                            else if (goToAction.Destination is FitRExplicitDestination fitr)
                                targetPage = fitr.PageNumber;
                            // NamedDestination does not expose a page number directly – skip it.

                            if (targetPage > 0)
                                destination = $"#page{targetPage}";
                            else
                                continue; // cannot resolve target page, skip
                        }
                        else
                        {
                            // Unsupported action type; skip
                            continue;
                        }

                        // Extract the visible text of the link using the link rectangle to limit extraction.
                        Aspose.Pdf.Rectangle linkRect = link.Rect; // fully qualified to avoid ambiguity
                        TextAbsorber absorber = new TextAbsorber();
                        // TextSearchOptions requires a bool argument (searchInAnnotations) – use true as default.
                        TextSearchOptions searchOptions = new TextSearchOptions(true)
                        {
                            Rectangle = linkRect
                        };
                        absorber.TextSearchOptions = searchOptions;
                        pageSix.Accept(absorber);
                        string displayedText = absorber.Text?.Trim() ?? string.Empty;

                        // Write a markdown list item
                        writer.WriteLine($"- [{displayedText}]({destination})");
                    }
                }
            }
        }

        Console.WriteLine($"Hyperlink list written to '{outputMdPath}'.");
    }
}
