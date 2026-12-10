// Move Vector Graphics to New Position on PDF Page
//
// Shows how to load a PDF, absorb all vector graphic elements from page 36 using GraphicsAbsorber,
// set each element's Position to (200,200), and save the updated document.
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
            // Ensure the document has at least 36 pages (1‑based indexing)
            if (doc.Pages.Count < 36)
            {
                Console.Error.WriteLine("The document does not contain page 36.");
                return;
            }

            Page page36 = doc.Pages[36];

            // Absorb all vector graphic elements on page 36
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page36);

                foreach (GraphicElement element in absorber.Elements)
                {
                    // Move each element so its lower‑left corner is at (200,200)
                    // The Position property is writable; set it directly.
                    element.Position = new Aspose.Pdf.Point(200, 200);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics repositioned and saved to '{outputPath}'.");
    }
}
