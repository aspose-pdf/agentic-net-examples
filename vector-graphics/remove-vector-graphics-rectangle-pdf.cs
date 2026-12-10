// Remove Vector Graphics Inside a Specified Rectangle
//
// Demonstrates loading a PDF, using GraphicsAbsorber to collect vector graphic elements on page 16,
// filtering those fully contained in a given rectangle, removing them, and saving the modified
// document.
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

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Page indices are 1‑based in Aspose.Pdf.
            Page page = doc.Pages[16];

            // Absorb all vector graphic elements from the target page.
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page);

                // Define the rectangle area whose graphics should be removed.
                Rectangle removalRect = new Rectangle(30, 30, 130, 130);

                // Iterate over each absorbed graphic element and delete those that lie completely inside the rectangle.
                foreach (GraphicElement element in absorber.Elements)
                {
                    // Each element has a bounding rectangle.
                    Rectangle bounds = element.Rectangle;

                    // Check if the element is fully contained within the removal rectangle.
                    if (bounds.LLX >= removalRect.LLX &&
                        bounds.LLY >= removalRect.LLY &&
                        bounds.URX <= removalRect.URX &&
                        bounds.URY <= removalRect.URY)
                    {
                        // Remove the element from the page.
                        // In recent Aspose.Pdf versions the method is Remove() instead of Delete().
                        element.Remove();
                    }
                }
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
