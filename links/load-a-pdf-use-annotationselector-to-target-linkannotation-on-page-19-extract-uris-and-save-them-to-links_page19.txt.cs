// Load A Pdf Use Annotationselector To Target Linkannotation On Page 19 Extract Uris And Save Them
// To Links_Page19.Txt
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "links_page19.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based
            const int targetPageNumber = 19;

            if (targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[targetPageNumber];

            // Filter only LinkAnnotation objects on the page using LINQ
            IEnumerable<Annotation> linkAnnotations = page.Annotations
                .Where(a => a.AnnotationType == AnnotationType.Link);

            List<string> uris = new List<string>();

            foreach (Annotation annotation in linkAnnotations)
            {
                // Cast to LinkAnnotation to access the Action property
                if (annotation is LinkAnnotation link)
                {
                    // The Action for a URI link is a GoToURIAction; retrieve the URL via the URI property
                    if (link.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                    {
                        uris.Add(uriAction.URI);
                    }
                }
            }

            // Write the extracted URIs to a text file
            using (StreamWriter writer = new StreamWriter(outputTxtPath))
            {
                foreach (string uri in uris)
                {
                    writer.WriteLine(uri);
                }
            }

            Console.WriteLine($"Extracted {uris.Count} link(s) from page {targetPageNumber} to '{outputTxtPath}'.");
        }
    }
}
