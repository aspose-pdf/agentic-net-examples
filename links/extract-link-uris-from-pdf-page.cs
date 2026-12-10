// Extract Link URIs from PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, access a specific page, filter LinkAnnotation objects,
// retrieve their URI actions, and write the extracted URLs to a text file.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Collect all URIs from LinkAnnotation objects on the page
            List<string> uris = new List<string>();
            foreach (Annotation annotation in page.Annotations)
            {
                // Filter only LinkAnnotation instances
                if (annotation is LinkAnnotation linkAnno)
                {
                    // The Action may be a GoToURIAction which holds the URI
                    if (linkAnno.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                    {
                        uris.Add(uriAction.URI);
                    }
                }
            }

            // Write the collected URIs to the output text file
            File.WriteAllLines(outputTxt, uris);
        }

        Console.WriteLine($"Extracted {outputTxt} successfully.");
    }
}
