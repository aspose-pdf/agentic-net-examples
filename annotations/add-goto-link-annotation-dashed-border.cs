// Add GoTo Link Annotation with Dashed Border to PDF
//
// Demonstrates loading a PDF, creating a link annotation that navigates to another page using
// GoToAction, applying a dashed 1‑point border, and saving the modified document.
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
            // Choose the page to place the link on (first page in this example)
            Page page = doc.Pages[1];

            // Define the rectangle area for the link annotation (coordinates: llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 500, 200, 550);

            // Create a GoToAction that jumps to page 2 (pages are 1‑based) using the page‑parameter constructor
            GoToAction goTo = new GoToAction(doc.Pages[2]);

            // Create the link annotation, assign the rectangle and the action
            LinkAnnotation link = new LinkAnnotation(page, rect)
            {
                Action = goTo
            };

            // Border for annotations requires the parent annotation in the constructor.
            // Set the border style to dashed and width to 1 point.
            link.Border = new Border(link)
            {
                Width = 1,
                Style = BorderStyle.Dashed
            };

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Link annotation added and saved to '{outputPath}'.");
    }
}
