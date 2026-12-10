// Delete Graphics Within a Rectangle on a PDF Page
//
// Demonstrates how to load a PDF, absorb all vector graphics on page 25, identify those
// intersecting a specified rectangle, delete the matching graphics, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector;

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
            // Verify that page 25 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 25)
            {
                Console.Error.WriteLine("The document contains fewer than 25 pages.");
                return;
            }

            // Retrieve page 25
            Page page = doc.Pages[25];

            // Absorb all graphics on the page
            var absorber = new GraphicsAbsorber();
            absorber.Visit(page);

            // Define the rectangle area (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
            var targetRect = new Rectangle(60, 60, 160, 160);

            // Collect graphics that intersect the rectangle
            var graphicsToDelete = new GraphicElementCollection();
            foreach (GraphicElement element in absorber.Elements)
            {
                Rectangle bounds = element.Rectangle;
                bool intersects = bounds.LLX < targetRect.URX && bounds.URX > targetRect.LLX &&
                                 bounds.LLY < targetRect.URY && bounds.URY > targetRect.LLY;
                if (intersects)
                {
                    graphicsToDelete.Add(element);
                }
            }

            // Delete the collected graphics
            if (graphicsToDelete.Count > 0)
            {
                page.DeleteGraphics(graphicsToDelete);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
