// Add Link Annotation with GoToURIAction to PDF Page
//
// Demonstrates how to place a clickable link annotation on a specific PDF page that opens a web URL
// using a GoToURIAction, then saves the updated document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 4 pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            // Page indexing is 1‑based in Aspose.Pdf
            Page page = doc.Pages[4];

            // Define the annotation rectangle (llx, lly, urx, ury)
            // Adjust coordinates as needed for your PDF layout
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a LinkAnnotation with a GoToURIAction pointing to the URL
            LinkAnnotation link = new LinkAnnotation(page, rect)
            {
                Action = new GoToURIAction("https://example.com")
            };

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Link annotation added and saved to '{outputPath}'.");
    }
}