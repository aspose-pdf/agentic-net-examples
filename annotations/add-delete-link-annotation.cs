// Add and Remove Link Annotation in PDF
//
// Shows how to load a PDF, create a link annotation that opens a URL, add it to a page, delete it
// by reference, and save the modified document.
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

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Work with the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Define the rectangle area for the link annotation
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);

            // Create a link annotation that opens a URL
            LinkAnnotation link = new LinkAnnotation(page, rect);
            // Correct action class for opening a URI
            link.Action = new GoToURIAction("https://example.com");

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Delete the annotation we just added (use Remove, not RemoveAt)
            page.Annotations.Remove(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
