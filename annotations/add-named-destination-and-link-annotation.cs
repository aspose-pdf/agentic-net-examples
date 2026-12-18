// Add Named Destination and Link Annotation to PDF
//
// Demonstrates how to create a named destination on a specific page and link to it using a
// LinkAnnotation with a GoToAction, then save the updated PDF.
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
            // Ensure the document has at least 6 pages
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("Document does not contain page 6.");
                return;
            }

            // Create a named destination "Section2" that points to page 6 (top‑left corner)
            Page targetPage = doc.Pages[6]; // 1‑based indexing
            // XYZExplicitDestination expects coordinates: left, top, zoom.
            // Use (0, page height) for top‑left corner and a zoom of 1.
            var xyzDest = new XYZExplicitDestination(targetPage, 0, targetPage.PageInfo.Height, 1);
            doc.NamedDestinations.Add("Section2", xyzDest);

            // Create a link annotation on page 6 that points to the named destination
            // Define the rectangle area for the clickable link (example coordinates)
            var linkRect = new Rectangle(100, 500, 300, 550);
            var link = new LinkAnnotation(targetPage, linkRect)
            {
                // GoToAction that references the named destination
                Action = new GoToAction(doc, "Section2")
            };

            // Add the annotation to the page
            targetPage.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with named destination and link: {outputPath}");
    }
}
