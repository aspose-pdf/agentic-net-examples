// Add Link Annotation with GoTo Action to PDF
//
// Demonstrates loading a PDF, creating a link annotation on the first page that navigates to page 2
// using an XYZ explicit destination, and saving the modified document.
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
            // Verify that the document has at least two pages (page 2 will be the target)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document must contain at least two pages.");
                return;
            }

            // Define the clickable rectangle on page 1 (coordinates: llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a link annotation that points to the rectangle area on page 1
            // NOTE: LinkAnnotation requires the owning Page and the rectangle.
            LinkAnnotation link = new LinkAnnotation(doc.Pages[1], rect);

            // Destination: page 2, default zoom (zoom = 0), top‑left corner (0,0)
            XYZExplicitDestination destination = new XYZExplicitDestination(2, 0, 0, 0);
            GoToAction goTo = new GoToAction(destination);
            link.Action = goTo;

            // Add the annotation to the first page
            doc.Pages[1].Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
