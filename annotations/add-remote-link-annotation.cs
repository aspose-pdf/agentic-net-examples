// Add Remote GoTo Link Annotation to PDF
//
// Demonstrates how to load a PDF, create a LinkAnnotation with a GoToRemoteAction that opens
// another PDF at a specific page, and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Actions, HighlightingMode, etc. live here

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string remotePdf  = "Appendix.pdf";
        const int    remotePage = 3;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Use the first page (1‑based indexing) as the host for the link annotation
                Page page = doc.Pages[1];

                // Define the clickable rectangle (coordinates in points)
                Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

                // Create the link annotation
                LinkAnnotation link = new LinkAnnotation(page, rect);

                // Set up a remote GoTo action to open Appendix.pdf at page 3
                // GoToRemoteAction resides in Aspose.Pdf.Annotations
                GoToRemoteAction remoteAction = new GoToRemoteAction(remotePdf, remotePage);
                link.Action = remoteAction;

                // Optional: visual feedback when the link is clicked
                link.Highlighting = HighlightingMode.Push;

                // Add the annotation to the page
                page.Annotations.Add(link);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with remote link: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
