// Add Remote Link Annotation to PDF
//
// Shows how to create a LinkAnnotation with a GoToRemoteAction that points to a PDF file in a
// subfolder, add it to a page, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Actions, Destination, HighlightingMode, etc.

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string remotePdfPath = "subfolder/target.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("Document contains no pages.");
                return;
            }

            // Define the rectangle area for the link annotation (coordinates in points)
            Rectangle rect = new Rectangle(100, 700, 300, 750);

            // Create a LinkAnnotation on the first page
            LinkAnnotation link = new LinkAnnotation(doc.Pages[1], rect);

            // Configure a GoToRemoteAction that points to a PDF in a subfolder.
            // The constructor takes the file specification and the target page number (1‑based).
            GoToRemoteAction remoteAction = new GoToRemoteAction(remotePdfPath, 1);

            // Assign the action to the annotation
            link.Action = remoteAction;

            // Add the annotation to the page's annotation collection
            doc.Pages[1].Annotations.Add(link);

            // Save the modified document (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Link annotation added and saved to '{outputPath}'.");
    }
}
