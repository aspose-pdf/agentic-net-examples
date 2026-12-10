// Delete Vector Graphics Within a Rectangle on a PDF Page
//
// The example loads a PDF, uses GraphicsAbsorber to collect vector graphics on page 43, selects
// those whose bounds lie completely inside a 25‑125 rectangle, removes them with DeleteGraphics,
// and saves the result.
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

        // Load the PDF document with deterministic disposal
        using (var doc = new Document(inputPath))
        {
            // Ensure the document has at least 43 pages (1‑based index)
            if (doc.Pages.Count < 43)
            {
                Console.Error.WriteLine("Document does not contain page 43.");
                return;
            }

            // Access page 43
            Page page = doc.Pages[43];

            // Rectangle that defines the area of interest
            var targetRect = new Aspose.Pdf.Rectangle(25, 25, 125, 125);

            // Absorb all vector graphics on the page
            using (var absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page);

                // Collect graphics whose bounds are completely inside the target rectangle
                var toDelete = new GraphicElementCollection();
                foreach (GraphicElement element in absorber.Elements)
                {
                    if (IsInside(targetRect, element.Rectangle))
                    {
                        toDelete.Add(element);
                    }
                }

                // Delete the collected graphics from the page
                page.DeleteGraphics(toDelete);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics removed and saved to '{outputPath}'.");
    }

    // Returns true if 'inner' rectangle is completely inside 'outer' rectangle
    static bool IsInside(Aspose.Pdf.Rectangle outer, Aspose.Pdf.Rectangle inner)
    {
        return inner.LLX >= outer.LLX &&
               inner.LLY >= outer.LLY &&
               inner.URX <= outer.URX &&
               inner.URY <= outer.URY;
    }
}