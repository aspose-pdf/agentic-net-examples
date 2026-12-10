// Create PDF with Multiple Overlapping Rectangles
//
// Demonstrates how to use Aspose.Pdf's Graph object to draw several solid‑color rectangles with
// distinct Z‑order and save the result as a PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "MultiRectangles.pdf";

        // Ensure the output directory exists
        string outputDir = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(outputPath));
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page to the document
            Page page = doc.Pages.Add();

            // Create a Graph that covers the whole page. The Graph constructor takes only width and height.
            Graph graph = new Graph(page.PageInfo.Width, page.PageInfo.Height)
            {
                Left = 0,
                Top = 0
            };

            // Rectangle 1 – red, placed at (50, 500), size 200x100 (bottom layer)
            var rect1 = new Aspose.Pdf.Drawing.Rectangle(50, 500, 200, 100);
            rect1.GraphInfo.FillColor = Color.Red;               // solid fill
            rect1.GraphInfo.Color = Color.Transparent;           // no stroke
            graph.Shapes.Add(rect1); // added first → drawn first (bottom)

            // Rectangle 2 – green, overlapping the first, placed at (150, 550), size 200x100 (middle layer)
            var rect2 = new Aspose.Pdf.Drawing.Rectangle(150, 550, 200, 100);
            rect2.GraphInfo.FillColor = Color.Green;
            rect2.GraphInfo.Color = Color.Transparent;
            graph.Shapes.Add(rect2); // added second → drawn over rect1

            // Rectangle 3 – blue, overlapping the previous ones, placed at (250, 600), size 200x100 (top layer)
            var rect3 = new Aspose.Pdf.Drawing.Rectangle(250, 600, 200, 100);
            rect3.GraphInfo.FillColor = Color.Blue;
            rect3.GraphInfo.Color = Color.Transparent;
            graph.Shapes.Add(rect3); // added last → drawn on top

            // Add the graph (which now contains the three rectangles) to the page
            page.Paragraphs.Add(graph);

            // Save the document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with multiple rectangles saved to '{outputPath}'.");
    }
}