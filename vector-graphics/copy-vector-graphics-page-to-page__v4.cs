// Copy Vector Graphics from One PDF Page to Another
//
// Demonstrates how to extract all vector graphics from page 27 of a PDF using GraphicsAbsorber and
// add them to page 28, then save the modified document.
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
            // Ensure the document has at least 28 pages
            if (doc.Pages.Count < 28)
            {
                Console.Error.WriteLine("Document does not contain page 27 and 28.");
                return;
            }

            // Page indices are 1‑based in Aspose.Pdf
            Page page27 = doc.Pages[27];
            Page page28 = doc.Pages[28];

            // Absorb all vector graphics from page 27
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page27); // correct way to collect graphics

                // Add each extracted graphic to page 28
                foreach (GraphicElement element in absorber.Elements)
                {
                    element.AddOnPage(page28);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics from page 27 have been copied to page 28 and saved as '{outputPath}'.");
    }
}
