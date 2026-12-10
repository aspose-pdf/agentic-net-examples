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
        const string outputPath = "links_summary.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Ensure the document has at least 18 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 18)
            {
                Console.Error.WriteLine("The document does not contain page 18.");
                return;
            }

            // Retrieve page 18
            Page page = doc.Pages[18];

            // Collect all link destinations on the page
            List<string> linkDestinations = new List<string>();

            foreach (Annotation annot in page.Annotations)
            {
                if (annot is LinkAnnotation link && link.Action != null)
                {
                    // Handle external URI actions
                    if (link.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                    {
                        linkDestinations.Add(uriAction.URI);
                    }
                    // Handle GoTo actions (internal page references)
                    else if (link.Action is GoToAction goTo && goTo.Destination != null)
                    {
                        // Destination can be a page number or a named destination
                        linkDestinations.Add($"GoTo: {goTo.Destination}");
                    }
                    // Other action types can be added here as needed
                }
            }

            // Write summary to a text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Page 18 Link Summary");
                writer.WriteLine($"Total Links: {linkDestinations.Count}");
                writer.WriteLine();

                for (int i = 0; i < linkDestinations.Count; i++)
                {
                    writer.WriteLine($"Link {i + 1}: {linkDestinations[i]}");
                }
            }

            Console.WriteLine($"Link summary written to '{outputPath}'.");
        }
    }
}
