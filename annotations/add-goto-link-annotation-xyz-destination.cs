// Add Link Annotation with XYZ Destination and 150% Zoom
//
// Demonstrates loading a PDF, creating a LinkAnnotation that uses a GoToAction with an
// XYZExplicitDestination set to 150% zoom, and saving the modified document.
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
            // Choose the page where the link annotation will be placed (first page)
            Page page = doc.Pages[1];

            // Define the rectangle area for the clickable link (coordinates in points)
            // Fully qualify Rectangle to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 700, 300, 750);

            // Create the link annotation
            LinkAnnotation link = new LinkAnnotation(page, linkRect);

            // Create a GoToAction that points to page 1 with XYZ explicit destination
            // XYZExplicitDestination(pageNumber, left, top, zoom)
            // Zoom factor 1.5 corresponds to 150%
            XYZExplicitDestination destination = new XYZExplicitDestination(1, 0, 0, 1.5);
            GoToAction goTo = new GoToAction(destination);

            // Assign the action to the link annotation
            link.Action = goTo;

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with link annotation to '{outputPath}'.");
    }
}