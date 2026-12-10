// Copy Vector Graphics from One PDF Page to Another
//
// Demonstrates how to extract vector graphics from page 37 of a PDF using GraphicsAbsorber and add
// them to page 38 with AddOnPage, then save the document.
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
            // Aspose.Pdf uses 1‑based page indexing.
            // Ensure the document has at least 38 pages.
            if (doc.Pages.Count < 38)
            {
                Console.Error.WriteLine("Document does not contain page 37 and 38.");
                return;
            }

            // Page 37 – source of graphics.
            Page sourcePage = doc.Pages[37];

            // Page 38 – destination where graphics will be added.
            Page targetPage = doc.Pages[38];

            // Absorb all vector graphics from page 37.
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(sourcePage);

                // Add each absorbed graphic element to page 38.
                foreach (GraphicElement element in absorber.Elements)
                {
                    element.AddOnPage(targetPage);
                }
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics from page 37 have been added to page 38 and saved as '{outputPath}'.");
    }
}
