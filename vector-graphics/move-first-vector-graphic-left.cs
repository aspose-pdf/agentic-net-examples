// Move First Vector Graphic Left on PDF Page
//
// Demonstrates loading a PDF, using GraphicsAbsorber to capture vector graphics from page 6,
// shifting the first graphic 15 units to the left by adjusting its transformation matrix, and
// saving the modified document.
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
            // Page indices are 1‑based; get page 6
            Page page = doc.Pages[6];

            // Absorb all vector graphics objects from the page
            using (var absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page);

                // If there is at least one graphic element, move the first one 15 units to the left
                if (absorber.Elements.Count > 0)
                {
                    // Elements collection is also 1‑based
                    GraphicElement element = absorber.Elements[1];
                    // Adjust the transformation matrix: translate X by -15 (left)
                    // In Aspose.Pdf the translation components are E (X) and F (Y)
                    element.Matrix.E -= 15;
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
