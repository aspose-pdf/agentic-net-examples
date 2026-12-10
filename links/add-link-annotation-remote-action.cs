// Add Link Annotation with Border and Remote GoTo Action
//
// Demonstrates how to place a link annotation with a colored border on a PDF page and assign a
// GoToRemoteAction that opens another PDF at a specific page.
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
        const string remotePdf = "remote.pdf"; // PDF to navigate to

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Choose the page where the link annotation will be placed (first page)
            Page page = doc.Pages[1];

            // Define the rectangle area for the annotation (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a LinkAnnotation with the rectangle
            LinkAnnotation link = new LinkAnnotation(page, rect);

            // Configure the border: solid line, width 1, blue color
            // Border requires the parent annotation in its constructor and has no Color property.
            link.Color = Aspose.Pdf.Color.Blue; // border colour
            link.Border = new Border(link)
            {
                Width = 1,
                Style = BorderStyle.Solid
            };

            // Assign a GoToRemoteAction that opens another PDF at page 2
            // The constructor takes the file path and the target page number.
            link.Action = new GoToRemoteAction(remotePdf, 2);

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with link annotation to '{outputPath}'.");
    }
}
