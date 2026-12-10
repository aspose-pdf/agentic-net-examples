// Add Remote Link Annotation to PDF Page
//
// Demonstrates how to place a LinkAnnotation on page three that opens an external PDF using a
// GoToRemoteAction, and then saves the updated document.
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
        const string outputPath = "output_with_link.pdf";
        const string targetFile = "target.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("Document does not contain a third page.");
                return;
            }

            // Page 3 where the annotation will be placed (1‑based indexing)
            Page page = doc.Pages[3];

            // Rectangle defining the clickable area (coordinates are in points)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // GoToRemoteAction constructor requires the external PDF path and the destination page number
            GoToRemoteAction remoteAction = new GoToRemoteAction(targetFile, 1);

            // Create the link annotation and assign the action
            LinkAnnotation link = new LinkAnnotation(page, rect)
            {
                Action = remoteAction,
                Color = Color.Blue // Aspose.Pdf.Color
            };

            // Border must be created with the owning annotation as the constructor argument
            link.Border = new Border(link) { Width = 1, Style = BorderStyle.Solid };

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Link annotation added and saved to '{outputPath}'.");
    }
}
