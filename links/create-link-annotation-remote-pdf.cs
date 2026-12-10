// Create Link Annotation with Remote PDF Action
//
// Demonstrates how to add a link annotation on page 3 of a PDF that opens an external PDF using a
// GoToRemoteAction, then saves the modified document.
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
        const string inputPath = "input.pdf";          // source PDF
        const string outputPath = "output.pdf";        // result PDF
        const string externalPdfPath = "external.pdf"; // PDF to link to

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        if (!File.Exists(externalPdfPath))
        {
            Console.Error.WriteLine($"External PDF not found: {externalPdfPath}");
            return;
        }

        // Load the document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 3 pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("Document does not contain page 3.");
                return;
            }

            // Create a rectangle area on page 3 (coordinates are in points)
            // llx, lly = lower‑left corner; urx, ury = upper‑right corner
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Get page 3 reference
            Page page3 = doc.Pages[3];

            // Create the link annotation with the page and rectangle
            LinkAnnotation link = new LinkAnnotation(page3, rect);

            // Define a GoToRemoteAction that opens an external PDF at page 1
            // The constructor takes the file path and the destination page number (1‑based)
            GoToRemoteAction remoteAction = new GoToRemoteAction(externalPdfPath, 1);

            // Attach the action to the link annotation
            link.Action = remoteAction;

            // Add the annotation to page 3
            page3.Annotations.Add(link);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Link annotation added and saved to '{outputPath}'.");
    }
}
