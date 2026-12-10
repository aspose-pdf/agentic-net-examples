// Shift Vector Graphics Upward on PDF Page
//
// Loads a PDF, uses GraphicsAbsorber to capture vector graphics on the first page, moves each
// graphic 40 units upward by adjusting its transformation matrix, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // Matrix type
using Aspose.Pdf.Vector; // GraphicsAbsorber and GraphicElement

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
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Absorb all vector graphics on the page (GraphicsAbsorber lives in Aspose.Pdf.Vector)
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page); // Page.Accept does not have an overload for GraphicsAbsorber

                // Shift each graphic 40 units upward (increase Y‑translation component)
                foreach (GraphicElement element in absorber.Elements)
                {
                    // The transformation matrix defines the position of the graphic
                    Matrix matrix = element.Matrix;
                    if (matrix != null)
                    {
                        matrix.F += 40; // Y‑translation (upward shift)
                    }
                }
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics shifted and saved to '{outputPath}'.");
    }
}
