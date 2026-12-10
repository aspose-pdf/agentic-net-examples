// Add GoTo Link Annotation with XYZ Destination
//
// Demonstrates how to add a link annotation to a PDF page that uses a GoToAction with an XYZ
// explicit destination to jump to page 5 at specific coordinates.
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
            // Choose a page to place the link annotation (e.g., first page)
            Page page = doc.Pages[1];

            // Define the rectangle area for the clickable link
            // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the link annotation
            LinkAnnotation link = new LinkAnnotation(page, linkRect);

            // Set the GoToAction with an XYZ explicit destination:
            // Navigate to page 5 (1‑based index) at coordinates (100,200) with default zoom (0 means unchanged)
            GoToAction action = new GoToAction(new XYZExplicitDestination(5, 100, 200, 0));
            link.Action = action;

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with link annotation to '{outputPath}'.");
    }
}