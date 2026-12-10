// Copy Vector Graphics from One PDF Page to Another
//
// Shows how to extract vector graphics from a source page using GraphicsAbsorber and add each
// graphic to a different page with AddOnPage, then save the modified PDF.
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

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 19)
            {
                Console.Error.WriteLine("Document must contain at least 19 pages.");
                return;
            }

            Page sourcePage = doc.Pages[18]; // page numbers are 1‑based
            Page targetPage = doc.Pages[19];

            // Absorb vector graphics from the source page
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(sourcePage);

                // Add each extracted graphic element to the target page
                foreach (GraphicElement element in absorber.Elements)
                {
                    element.AddOnPage(targetPage);
                }
            }

            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
