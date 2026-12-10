// Add External Hyperlinks to PDF Pages
//
// Shows how to load a PDF, create LinkAnnotation objects with GoToURIAction on different pages, and
// save the modified document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add hyperlink on page 1
            AddLink(doc, 1, 100, 700, 200, 720, "https://example.com/page1");

            // Add hyperlink on page 2
            AddLink(doc, 2, 50, 500, 250, 520, "https://example.com/page2");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }

    // Helper to create a LinkAnnotation with a GoToURIAction
    static void AddLink(Document doc, int pageNumber, double llx, double lly, double urx, double ury, string uri)
    {
        // Validate page number (Aspose.Pdf uses 1‑based indexing)
        if (pageNumber < 1 || pageNumber > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Invalid page number: {pageNumber}");
            return;
        }

        // Define the clickable rectangle area
        Rectangle rect = new Rectangle(llx, lly, urx, ury);

        // Create the external URI action
        GoToURIAction uriAction = new GoToURIAction(uri);

        // Create the link annotation, assign the action and make the border invisible
        LinkAnnotation link = new LinkAnnotation(doc.Pages[pageNumber], rect) { Action = uriAction };
        link.Border = new Border(link) { Width = 0 };

        // Attach the annotation to the specified page
        doc.Pages[pageNumber].Annotations.Add(link);
    }
}