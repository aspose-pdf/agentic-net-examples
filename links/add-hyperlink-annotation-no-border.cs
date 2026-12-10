// Add Hyperlink Annotation with No Border to PDF
//
// Demonstrates loading a PDF, creating a link annotation that points to an external URL, setting
// its border width to zero, and saving the updated document.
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
        const string outputPath = "hyperlinked.pdf";
        const string url = "https://example.com";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Assume we add the hyperlink to the first page
            Page page = doc.Pages[1];

            // Define the clickable rectangle (llx, lly, urx, ury) in points
            // Fully qualify Rectangle to avoid ambiguity with System.Drawing
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a link annotation
            LinkAnnotation link = new LinkAnnotation(page, rect);

            // Use a remote action to open an external URL (Aspose.Pdf uses GoToRemoteAction for URLs as well)
            link.Action = new GoToRemoteAction(url, 0);

            // Set border width to zero (no visible border)
            link.Border = new Border(link);
            link.Border.Width = 0;

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Hyperlinked PDF saved to '{outputPath}'.");
    }
}
