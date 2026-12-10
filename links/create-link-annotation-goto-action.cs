// Create Link Annotation with GoTo Action to a Specific Page Position
//
// Demonstrates how to add a clickable link annotation that jumps to page two at coordinates
// (50,750) using a GoToAction with XYZExplicitDestination, and then saves the PDF.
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
            // Define the rectangle area on the first page that will act as the clickable link
            // (lower-left X, lower-left Y, upper-right X, upper-right Y)
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 700, 200, 750);

            // Create the LinkAnnotation on page 1
            Page sourcePage = doc.Pages[1];
            LinkAnnotation link = new LinkAnnotation(sourcePage, linkRect);

            // Create a GoToAction that jumps to page 2 at coordinates (50, 750)
            // XYZExplicitDestination(pageNumber, left, top, zoom)
            // pageNumber is 1‑based, zoom = 0 means retain current zoom
            GoToAction goTo = new GoToAction(new XYZExplicitDestination(2, 50, 750, 0));

            // Assign the action to the annotation
            link.Action = goTo;

            // Add the annotation to the page's annotation collection
            sourcePage.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with LinkAnnotation to '{outputPath}'.");
    }
}