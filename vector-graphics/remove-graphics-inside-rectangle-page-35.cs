using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Vector; // for GraphicsAbsorber and GraphicElementCollection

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

        // Load the PDF
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 35 pages (1‑based indexing)
            if (doc.Pages.Count < 35)
            {
                Console.Error.WriteLine("The document has fewer than 35 pages.");
                return;
            }

            // Get page 35
            Page page = doc.Pages[35];

            // Use GraphicsAbsorber to collect all graphic elements on the page
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page);

                // Define the rectangle area (llx, lly, urx, ury) in user space coordinates
                Aspose.Pdf.Rectangle area = new Aspose.Pdf.Rectangle(0, 0, 300, 300);

                // Build a collection of graphics that lie completely inside the rectangle
                GraphicElementCollection toDelete = new GraphicElementCollection();
                foreach (GraphicElement element in absorber.Elements)
                {
                    Aspose.Pdf.Rectangle r = element.Rectangle;
                    // Check if the element is fully inside the target area
                    if (r.LLX >= area.LLX && r.LLY >= area.LLY && r.URX <= area.URX && r.URY <= area.URY)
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

        Console.WriteLine($"Graphics inside the rectangle were removed and saved to '{outputPath}'.");
    }
}
