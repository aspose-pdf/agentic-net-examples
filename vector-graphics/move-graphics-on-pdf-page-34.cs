// Move Graphics on PDF Page 34
//
// Demonstrates loading a PDF, using GraphicsAbsorber to capture vector graphics from a specific
// page, shifting each element's position, and saving the updated document.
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

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based. Ensure page 34 exists.
            if (doc.Pages.Count < 34)
            {
                Console.Error.WriteLine("The document has fewer than 34 pages.");
                return;
            }

            Page page = doc.Pages[34];

            // GraphicsAbsorber lives in Aspose.Pdf.Vector and implements IDisposable.
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page); // Absorb graphics from page 34.

                // Iterate over each graphic element and shift its position.
                foreach (GraphicElement element in absorber.Elements)
                {
                    // Position is a Point (X, Y).
                    Aspose.Pdf.Point oldPos = element.Position;
                    Aspose.Pdf.Point newPos = new Aspose.Pdf.Point(
                        oldPos.X - 15, // move 15 units left
                        oldPos.Y + 10  // move 10 units up
                    );
                    element.Position = newPos;
                }
            }

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics on page 34 have been moved and saved to '{outputPath}'.");
    }
}
