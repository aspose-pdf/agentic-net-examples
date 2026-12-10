// Copy Vector Graphics from Page 7 to Page 8
//
// Shows how to use Aspose.Pdf's GraphicsAbsorber to extract vector graphics from a specific page
// and add each graphic to another page with AddOnPage, then save the PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector; // GraphicsAbsorber lives here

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
            // Ensure the document has at least 8 pages.
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The document must contain at least 8 pages.");
                return;
            }

            // Absorb all vector graphics objects from page 7.
            // Page indexing in Aspose.Pdf is 1‑based.
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(doc.Pages[7]);

                // Add each extracted graphic to page 8 individually.
                // absorber.Elements returns a collection of GraphicElement.
                foreach (GraphicElement graphic in absorber.Elements)
                {
                    // AddOnPage attaches the graphic to the specified page.
                    graphic.AddOnPage(doc.Pages[8]);
                }
            }

            // Save the modified document as PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics from page 7 have been added to page 8 and saved to '{outputPath}'.");
    }
}
