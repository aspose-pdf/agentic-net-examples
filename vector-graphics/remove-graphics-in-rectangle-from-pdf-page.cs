// Delete Vector Graphics Within a Specified Rectangle on a PDF Page
//
// Shows how to load a PDF, absorb vector graphics from page 4, select those intersecting a given
// rectangle, delete them from the page, and save the updated document.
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 4 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document does not contain a page 4.");
                return;
            }

            // Access page 4
            Page page = doc.Pages[4];

            // Define the rectangle area to filter graphics (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
            Aspose.Pdf.Rectangle targetRect = new Aspose.Pdf.Rectangle(20, 20, 120, 120);

            // Absorb all vector graphics from the page
            using (var absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page);

                // Collect graphics that intersect the target rectangle
                var toDelete = new GraphicElementCollection();
                foreach (GraphicElement element in absorber.Elements)
                {
                    // Some elements may not have a bounding rectangle (e.g., empty XForm), guard against null
                    if (element.Rectangle == null) continue;

                    var r = element.Rectangle;
                    bool intersect = !(r.URX < targetRect.LLX ||
                                      r.URY < targetRect.LLY ||
                                      r.LLX > targetRect.URX ||
                                      r.LLY > targetRect.URY);
                    if (intersect)
                    {
                        toDelete.Add(element);
                    }
                }

                // Delete the selected graphics from the page
                if (toDelete.Count > 0)
                {
                    page.DeleteGraphics(toDelete);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics within the rectangle removed. Saved to '{outputPath}'.");
    }
}
