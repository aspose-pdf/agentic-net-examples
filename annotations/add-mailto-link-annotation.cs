// Add Mailto Link Annotation to PDF
//
// Demonstrates how to load an existing PDF, create a LinkAnnotation with a GoToURIAction that opens
// a mailto link, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("Document contains no pages.");
                return;
            }

            // Get the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Define the rectangle area for the link annotation (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 300, 720);

            // Create a GoToURIAction that opens a mailto link
            GoToURIAction uriAction = new GoToURIAction("mailto:example@example.com");

            // Create the link annotation first, then assign its border (Border requires the parent annotation)
            LinkAnnotation link = new LinkAnnotation(page, rect)
            {
                Action = uriAction
            };
            // Invisible border – width set to 0
            link.Border = new Border(link) { Width = 0 };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with link annotation to '{outputPath}'.");
    }
}
