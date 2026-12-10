// Remove Graphics Within a Rectangle from a PDF Page
//
// Demonstrates loading a PDF, using a GraphicsAbsorber to capture vector graphics on a specific
// page, and removing any graphic elements that intersect a defined rectangle before saving the
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector; // GraphicsAbsorber lives here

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
            // Ensure the document has at least 5 pages
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Document does not contain page 5.");
                return;
            }

            // Define the rectangle (llx, lly, urx, ury) where graphics should be removed
            Rectangle targetRect = new Rectangle(10, 10, 200, 200);

            // Create a GraphicsAbsorber to collect graphics on page 5
            using (var absorber = new GraphicsAbsorber())
            {
                // Visit the specific page (pages are 1‑based)
                absorber.Visit(doc.Pages[5]);

                // Iterate over captured graphic elements and remove those that intersect the target rectangle
                foreach (GraphicElement element in absorber.Elements)
                {
                    // Check for intersection between the element's bounding rectangle and the target rectangle
                    Rectangle elRect = element.Rectangle;
                    bool intersects = !(elRect.URX < targetRect.LLX ||
                                        elRect.LLX > targetRect.URX ||
                                        elRect.URY < targetRect.LLY ||
                                        elRect.LLY > targetRect.URY);
                    if (intersects)
                    {
                        // Remove the element from the page content
                        element.Remove();
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
