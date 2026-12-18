// Create Link Annotation with Dashed Border
//
// Loads a PDF, adds a link annotation with a URI action, sets its border to a dashed style using a
// [3,2] dash pattern and width 1, then saves the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Get the first page (pages are 1‑based)
            Page page = doc.Pages[1];

            // Define the rectangle area for the link annotation
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);

            // Create a new link annotation
            LinkAnnotation link = new LinkAnnotation(page, rect);
            // Optional: set a URI action for the link
            link.Action = new GoToURIAction("https://example.com");

            // Configure the border: width 1, dashed style, dash pattern [3,2]
            link.Border = new Border(link)
            {
                Width = 1,
                Style = BorderStyle.Dashed,
                Dash = new Dash(new int[] { 3, 2 })
            };

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with dashed link annotation to '{outputPath}'.");
    }
}
