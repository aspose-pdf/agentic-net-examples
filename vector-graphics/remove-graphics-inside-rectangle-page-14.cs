// Remove Vector Graphics Inside a Rectangle on PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, absorbing vector graphic elements from page 14,
// removing those that lie completely within a specified rectangle, and saving the modified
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 14 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 14)
            {
                Console.Error.WriteLine("Document does not contain page 14.");
                return;
            }

            // Get page 14
            Page page = doc.Pages[14];

            // Absorb all vector graphic elements from the page
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page);

                // Define the rectangle area (0,0,50,50) in user space coordinates
                Aspose.Pdf.Rectangle targetRect = new Aspose.Pdf.Rectangle(0, 0, 50, 50);

                // Iterate over each graphic element and remove those that lie completely inside the target rectangle
                foreach (GraphicElement element in absorber.Elements)
                {
                    // Bounding box of the element
                    Aspose.Pdf.Rectangle gRect = element.Rectangle;

                    bool isInside =
                        gRect.LLX >= targetRect.LLX &&
                        gRect.LLY >= targetRect.LLY &&
                        gRect.URX <= targetRect.URX &&
                        gRect.URY <= targetRect.URY;

                    if (isInside)
                    {
                        // Remove the element from the page
                        element.Remove();
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
