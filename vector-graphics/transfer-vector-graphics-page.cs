// Transfer Vector Graphics from One PDF Page to Another
//
// Shows how to extract vector graphics from a source page using GraphicsAbsorber and copy them to a
// target page within the same PDF document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector; // required for GraphicsAbsorber and GraphicElement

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

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 10 pages
                if (doc.Pages.Count < 10)
                {
                    Console.Error.WriteLine("The document must contain at least 10 pages.");
                    return;
                }

                // Page 9 (source) – 1‑based indexing
                Page sourcePage = doc.Pages[9];

                // Absorb all vector graphics from page 9
                using (GraphicsAbsorber absorber = new GraphicsAbsorber())
                {
                    absorber.Visit(sourcePage); // extracts vector graphics from the page

                    // Page 10 (target) – 1‑based indexing
                    Page targetPage = doc.Pages[10];

                    // Add each extracted graphic element to the target page
                    foreach (GraphicElement element in absorber.Elements)
                    {
                        // AddOnPage creates a copy of the element on the specified page
                        element.AddOnPage(targetPage);
                    }
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Graphics transferred and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
