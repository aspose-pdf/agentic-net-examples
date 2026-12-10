// Add JavaScript Zoom Link to PDF Page
//
// Loads a PDF, adds a link annotation on the third page that runs JavaScript to set the view zoom,
// and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least three pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document does not contain a third page.");
                return;
            }

            // Get page three (1‑based indexing)
            Page page = doc.Pages[3];

            // Define the rectangle area (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 600);

            // Create a link annotation that runs JavaScript to zoom the view (e.g., 150%)
            LinkAnnotation link = new LinkAnnotation(page, rect)
            {
                Action = new JavascriptAction("zoom 150;"),
                Highlighting = HighlightingMode.Push,
                Color = Aspose.Pdf.Color.Red // optional border colour
            };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rectangle with JavaScript link saved to '{outputPath}'.");
    }
}
