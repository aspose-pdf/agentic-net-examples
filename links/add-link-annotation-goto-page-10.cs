// Add GoTo Link Annotation to PDF Page
//
// Demonstrates how to create a LinkAnnotation that navigates to page 10 using a GoToAction with an
// XYZExplicitDestination, and then saves the modified PDF.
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
        const string outputPath = "output_with_link.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Choose the page where the link annotation will appear (first page in this example)
            Page page = doc.Pages[1]; // 1‑based indexing

            // Define the rectangle area for the clickable link (coordinates in points)
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 700, 200, 750);

            // Create the LinkAnnotation on the selected page
            LinkAnnotation link = new LinkAnnotation(page, linkRect);

            // Create a GoToAction that points to page 10 using XYZExplicitDestination
            // XYZExplicitDestination(pageNumber, x, y, zoom)
            // Here we use (0,0) as the top‑left corner and 0 for zoom (default)
            XYZExplicitDestination destination = new XYZExplicitDestination(10, 0, 0, 0);
            GoToAction goTo = new GoToAction(destination);

            // Assign the action to the annotation
            link.Action = goTo;

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with link annotation to '{outputPath}'.");
    }
}