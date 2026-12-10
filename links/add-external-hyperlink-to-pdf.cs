// Add External Hyperlink to PDF with LinkAnnotation
//
// Shows how to load a PDF, create a LinkAnnotation that points to an external URL using
// GoToURIAction, add it to a page, and save the modified document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string url = "https://example.com";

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
                Console.Error.WriteLine("The PDF has no pages.");
                return;
            }

            // Choose the page where the hyperlink will be placed (first page)
            Page page = doc.Pages[1]; // 1‑based indexing

            // Define the rectangle area for the link annotation (llx, lly, urx, ury)
            // Adjust coordinates as needed; here we place a small box near the top‑left
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 300, 720);

            // Create the link annotation and assign a GoToURIAction for an external URL
            LinkAnnotation link = new LinkAnnotation(page, rect)
            {
                Action = new GoToURIAction(url)
            };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Hyperlink added and saved to '{outputPath}'.");
    }
}
