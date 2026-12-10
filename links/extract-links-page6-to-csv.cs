// Extract Links from PDF Page 6 to CSV
//
// Loads a PDF, retrieves page 6, extracts all URI link annotations, and writes them to a CSV file
// with page number, link index, and URL.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "links_page6.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 6 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document does not contain page 6.");
                return;
            }

            // Retrieve page 6
            Page page = doc.Pages[6];

            // Prepare CSV output
            using (StreamWriter writer = new StreamWriter(outputCsvPath))
            {
                // Write CSV header
                writer.WriteLine("Page,Index,URI");

                int linkIndex = 0;

                // Iterate over all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // Filter only link annotations
                    if (annotation is LinkAnnotation linkAnno)
                    {
                        // We are interested in URI actions (GoToURIAction)
                        if (linkAnno.Action is GoToURIAction uriAction)
                        {
                            linkIndex++;
                            string uri = uriAction.URI ?? string.Empty;

                            // Escape double quotes in the URI if any
                            string escapedUri = uri.Replace("\"", "\"\"");

                            // Write CSV line: Page, Index, URI
                            writer.WriteLine($"{6},{linkIndex},\"{escapedUri}\"");
                        }
                    }
                }
            }

            Console.WriteLine($"Link extraction completed. CSV saved to '{outputCsvPath}'.");
        }
    }
}
