// Count Graphic Elements on a PDF Page
//
// Shows how to use GraphicsAbsorber to count the graphic objects on a specific PDF page and write
// the total to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "graphic_count.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 11 pages (1‑based indexing)
            if (doc.Pages.Count < 11)
            {
                Console.Error.WriteLine("Document contains fewer than 11 pages.");
                return;
            }

            // Create a GraphicsAbsorber and visit page 11
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(doc.Pages[11]);

                // Total number of graphic elements on the page
                int graphicCount = absorber.Elements.Count;

                // Write the count to a text file
                File.WriteAllText(outputPath, graphicCount.ToString());
            }
        }

        Console.WriteLine($"Graphic element count saved to '{outputPath}'.");
    }
}