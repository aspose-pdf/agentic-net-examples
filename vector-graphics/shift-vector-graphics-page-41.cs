// Shift Vector Graphics on a PDF Page
//
// Shows how to load a PDF, extract all vector graphics from page 41 using GraphicsAbsorber, move
// them 30 points to the right by adjusting their transformation matrix, and save the updated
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

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 41 pages (1‑based indexing)
            if (doc.Pages.Count < 41)
            {
                Console.Error.WriteLine("The document does not contain page 41.");
                return;
            }

            // Absorb all vector graphics objects from page 41
            using (var absorber = new GraphicsAbsorber())
            {
                absorber.Visit(doc.Pages[41]);

                // Shift each graphic 30 units to the right by adjusting the translation component (E) of its matrix
                foreach (GraphicElement element in absorber.Elements)
                {
                    // The Matrix instance returned by the property is mutable; we can modify its components directly.
                    element.Matrix.E += 30; // move right by 30 points
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
