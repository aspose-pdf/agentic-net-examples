// Tag PDF Link Annotations for Accessibility
//
// Loads a PDF, scans each page for link annotations, creates corresponding logical structure
// LinkElements, adds them to the document's tag tree, and saves the tagged PDF while reporting the
// modifications.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "tagged_output.pdf";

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
                // Access the tagged content interface (makes the document tagged)
                ITaggedContent taggedContent = doc.TaggedContent;
                StructureElement root = taggedContent.RootElement;

                int linkCount = 0;

                // Iterate over all pages (Aspose.Pdf uses 1‑based indexing)
                for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
                {
                    Page page = doc.Pages[pageIndex];

                    // Find all link annotations on the current page
                    foreach (Annotation annotation in page.Annotations)
                    {
                        if (annotation is LinkAnnotation linkAnno)
                        {
                            // Retrieve the URL from the annotation's action (GoToURIAction)
                            string url = null;
                            if (linkAnno.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                            {
                                url = uriAction.URI;
                            }
                            else
                            {
                                // Fallback placeholder when no URI is present
                                url = "Link";
                            }

                            // Create a logical structure LinkElement for this annotation
                            LinkElement linkElement = taggedContent.CreateLinkElement();

                            // Set alternative text to the URL (or placeholder)
                            linkElement.AlternativeText = url;

                            // Optionally store the page number in the element's language property for reporting
                            linkElement.Language = $"Page {pageIndex}";

                            // Append the LinkElement to the root of the structure tree
                            root.AppendChild(linkElement);

                            linkCount++;
                        }
                    }
                }

                // Generate a simple modification report
                Console.WriteLine($"Processed PDF: {Path.GetFileName(inputPath)}");
                Console.WriteLine($"Total pages scanned: {doc.Pages.Count}");
                Console.WriteLine($"Link annotations found and tagged: {linkCount}");

                // Save the modified PDF (still PDF format)
                doc.Save(outputPath);
                Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
