// Add HTTPS Link Annotation to PDF
//
// Shows how to load a PDF, create a LinkAnnotation with a GoToURIAction that points to a secure
// HTTPS URL, add it to a page, and save the modified document.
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
        const string uri = "https://example.com";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Choose the page to place the annotation (first page in this example)
            Page page = doc.Pages[1];

            // Define the rectangle area for the link annotation (coordinates in points)
            Rectangle rect = new Rectangle(100, 700, 300, 720);

            // Create a LinkAnnotation with a GoToURIAction pointing to the HTTPS site
            LinkAnnotation link = new LinkAnnotation(page, rect)
            {
                Action = new GoToURIAction(uri)
            };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with link annotation to '{outputPath}'.");
    }
}
