// Add Multiple Link Annotations with GoToURIAction to PDF Pages
//
// The example opens an existing PDF, adds a LinkAnnotation with a GoToURIAction on two different
// pages, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Actions and annotation types live here

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_with_links.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document must contain at least two pages.");
                return;
            }

            // ----- Page 1: add a link annotation -----
            Page page1 = doc.Pages[1]; // 1‑based indexing
            // Define the clickable rectangle (llx, lly, urx, ury) in user space units
            Aspose.Pdf.Rectangle rect1 = new Aspose.Pdf.Rectangle(100, 700, 300, 750);
            // Create the link annotation and assign a GoToURIAction with the desired URL
            LinkAnnotation link1 = new LinkAnnotation(page1, rect1)
            {
                Action = new GoToURIAction("https://example.com/page1")
            };
            // Add the annotation to the page's annotation collection
            page1.Annotations.Add(link1);

            // ----- Page 2: add a different link annotation -----
            Page page2 = doc.Pages[2];
            Aspose.Pdf.Rectangle rect2 = new Aspose.Pdf.Rectangle(100, 600, 300, 650);
            LinkAnnotation link2 = new LinkAnnotation(page2, rect2)
            {
                Action = new GoToURIAction("https://example.com/page2")
            };
            page2.Annotations.Add(link2);

            // Save the modified PDF (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with link annotations to '{outputPath}'.");
    }
}
