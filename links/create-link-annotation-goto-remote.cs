// Create Link Annotation with GoToRemoteAction to Open a Local PDF
//
// Demonstrates how to add a clickable link annotation to a PDF page that opens another local PDF
// file using a GoToRemoteAction, then saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Actions, GoToRemoteAction, LinkAnnotation live here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";   // PDF to modify
        const string outputPath = "output.pdf"; // Modified PDF
        const string targetFile = "target.pdf"; // PDF opened by the link

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Define the clickable area for the link annotation
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the link annotation
            LinkAnnotation link = new LinkAnnotation(page, rect);

            // Create a GoToRemoteAction that opens the local PDF file (first page = 1)
            // The constructor expects a file path (string), not a FileSpecification.
            GoToRemoteAction remoteAction = new GoToRemoteAction(targetFile, 1);

            // Assign the action to the annotation
            link.Action = remoteAction;

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(link);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with link annotation: {outputPath}");
    }
}
