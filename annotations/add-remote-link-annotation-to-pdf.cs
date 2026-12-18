// Add Remote GoTo Link Annotation to PDF
//
// Demonstrates loading a PDF, creating a LinkAnnotation with a GoToRemoteAction that points to an
// external PDF page, and saving the modified document.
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
        const string targetFile = "Resources/Guide.pdf";
        const int targetPage = 1; // 1‑based page number in the remote PDF

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure we have at least one page
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The document has no pages.");
                return;
            }

            // Define the clickable area (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a remote‑go‑to action pointing to the external PDF and page
            GoToRemoteAction remoteAction = new GoToRemoteAction(targetFile, targetPage);

            // Create the link annotation on the first page and assign the action
            Page firstPage = doc.Pages[1];
            LinkAnnotation link = new LinkAnnotation(firstPage, rect)
            {
                Action = remoteAction,
                Color = Aspose.Pdf.Color.Blue // annotation colour; Border has no colour property
            };
            // Border must be instantiated with the owning annotation
            link.Border = new Border(link) { Width = 1 };

            // Add the annotation to the page
            firstPage.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Link annotation added and saved to '{outputPath}'.");
    }
}
