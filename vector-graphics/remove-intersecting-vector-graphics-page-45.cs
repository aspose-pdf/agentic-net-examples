// Remove Vector Graphics Intersecting a Rectangle on Page 45
//
// Loads a PDF, uses GraphicsAbsorber to collect vector graphic elements from page 45, removes any
// graphics that intersect the rectangle (100,100,200,200), and saves the modified document.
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
            // Ensure the document has at least 45 pages (1‑based indexing)
            if (doc.Pages.Count < 45)
            {
                Console.Error.WriteLine("Document does not contain page 45.");
                return;
            }

            // Get page 45
            Page page = doc.Pages[45];

            // Absorb all vector graphic elements from the page
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page);

                // Define the rectangle to test intersection (coordinates: llx, lly, urx, ury)
                Rectangle targetRect = new Rectangle(100, 100, 200, 200);

                // Iterate over each graphic element and remove those intersecting the target rectangle
                foreach (GraphicElement element in absorber.Elements)
                {
                    // Some elements may not have a bounding rectangle; skip those
                    Rectangle bounds = element.Rectangle;
                    if (bounds == null) continue;

                    bool intersects =
                        bounds.LLX < targetRect.URX &&
                        bounds.URX > targetRect.LLX &&
                        bounds.LLY < targetRect.URY &&
                        bounds.URY > targetRect.LLY;

                    if (intersects)
                    {
                        // Remove the graphic element from the page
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
