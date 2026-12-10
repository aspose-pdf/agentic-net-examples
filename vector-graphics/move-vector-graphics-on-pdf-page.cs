// Move Vector Graphics on PDF Page
//
// Loads a PDF, extracts all vector graphic elements from page 2 using GraphicsAbsorber, shifts each
// graphic 25 units to the right by updating its Position, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector; // GraphicsAbsorber and graphic element types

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a page 2.");
                return;
            }

            // Absorb all vector graphic objects from page 2
            GraphicsAbsorber absorber = new GraphicsAbsorber();
            absorber.Visit(doc.Pages[2]);

            // Shift each graphic 25 units to the right by adjusting its Position (Aspose.Pdf.Point)
            foreach (var element in absorber.Elements)
            {
                // Position is an Aspose.Pdf.Point (X, Y)
                var current = element.Position;
                element.Position = new Point(current.X + 25, current.Y);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics moved and saved to '{outputPath}'.");
    }
}
