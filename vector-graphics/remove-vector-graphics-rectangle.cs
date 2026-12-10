// Remove Vector Graphics Within a Rectangle on a PDF Page
//
// Shows how to load a PDF, absorb vector graphics on page 31, delete the graphics that intersect a
// defined rectangle, and save the modified document.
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
            // Page indices are 1‑based; work with page 31
            const int pageNumber = 31;
            if (pageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[pageNumber];

            // Absorb all vector graphics on the selected page
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page);

                // Define the rectangle area (llx, lly, urx, ury) where graphics will be removed
                // Use Aspose.Pdf.Rectangle (the PDF geometry type) for the removal area
                Rectangle removalRect = new Rectangle(5, 5, 55, 55);

                // Iterate over the absorbed graphic elements and delete those that intersect the rectangle
                foreach (GraphicElement element in absorber.Elements)
                {
                    // Some elements may not have a bounding rectangle; guard against null
                    if (element.Rectangle != null && RectanglesIntersect(element.Rectangle, removalRect))
                    {
                        element.Remove(); // Remove the graphic from the page
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }

    /// <summary>
    /// Determines whether two Aspose.Pdf.Rectangle objects intersect.
    /// </summary>
    private static bool RectanglesIntersect(Rectangle a, Rectangle b)
    {
        // Intersection test based on axis‑aligned bounding boxes
        return a.LLX < b.URX && a.URX > b.LLX && a.LLY < b.URY && a.URY > b.LLY;
    }
}
