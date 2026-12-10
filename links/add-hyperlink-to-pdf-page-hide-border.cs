// Add Hyperlink to PDF Page and Hide Its Border
//
// Loads a PDF, creates a link annotation on page 7 that navigates to the same page, hides the
// annotation border, and saves the updated document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 7 pages
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The document does not contain page 7.");
                return;
            }

            // Page 7 (1‑based indexing)
            Page page = doc.Pages[7];

            // Define the clickable rectangle (coordinates in points)
            double llx = 100; // lower‑left X
            double lly = 500; // lower‑left Y
            double urx = 300; // upper‑right X
            double ury = 550; // upper‑right Y
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(llx, lly, urx, ury);

            // Create a link annotation on the rectangle
            LinkAnnotation link = new LinkAnnotation(page, rect);

            // Set the action to a local hyperlink pointing to page 7
            // Use GoToAction for page navigation (LocalHyperlink expects a named destination)
            link.Action = new GoToAction(page);

            // Hide the border of the link annotation by setting its width to 0
            link.Border = new Border(link) { Width = 0 };

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Hyperlink added and saved to '{outputPath}'.");
    }
}
