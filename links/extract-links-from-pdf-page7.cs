// Extract Links from Page 7 of a PDF
//
// Shows how to load a PDF with Aspose.Pdf, access page 7, extract hyperlink annotations, and
// serialize the URLs to a JSON binary file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

namespace PdfLinkExtractor
{
    // Custom collection to hold extracted links
    public class LinkCollection
    {
        public List<string> Links { get; set; } = new List<string>();
    }

    class Program
    {
        static void Main()
        {
            const string inputPdfPath = "input.pdf";
            const string outputBinPath = "links_page7.bin";

            if (!File.Exists(inputPdfPath))
            {
                Console.Error.WriteLine($"File not found: {inputPdfPath}");
                return;
            }

            // Load PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // Ensure the document has at least 7 pages (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 7)
                {
                    Console.Error.WriteLine("The document has fewer than 7 pages.");
                    return;
                }

                // Get page 7
                Page page7 = doc.Pages[7];

                // Prepare collection for links
                LinkCollection linkCollection = new LinkCollection();

                // Iterate over annotations on page 7 and extract link URIs
                foreach (Annotation annotation in page7.Annotations)
                {
                    if (annotation is LinkAnnotation linkAnno && linkAnno.Action is GoToURIAction uriAction)
                    {
                        // Add the URI to the collection
                        linkCollection.Links.Add(uriAction.URI);
                    }
                }

                // Serialize the collection to a binary (JSON) file using System.Text.Json
                using (FileStream fs = new FileStream(outputBinPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = false };
                    JsonSerializer.Serialize(fs, linkCollection, options);
                }

                Console.WriteLine($"Extracted {linkCollection.Links.Count} link(s) from page 7 and saved to '{outputBinPath}'.");
            }
        }
    }
}
