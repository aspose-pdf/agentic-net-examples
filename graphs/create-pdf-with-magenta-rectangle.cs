// Create PDF with Magenta Rectangle Using Graph
//
// Demonstrates how to generate a PDF document, add a full‑page Graph, and draw a rectangle with a
// magenta fill and black border.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "MagentaRect.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph that covers the whole page.
            var graph = new Graph(page.PageInfo.Width, page.PageInfo.Height)
            {
                Left = 0,
                Top = 0
            };

            // Use the drawing rectangle (fully qualified) to avoid ambiguity.
            var rect = new Aspose.Pdf.Drawing.Rectangle(100f, 500f, 200f, 100f);
            rect.GraphInfo.FillColor = Color.FromRgb(1.0, 0.0, 1.0); // magenta fill
            rect.GraphInfo.Color = Color.Black;                    // black border
            rect.GraphInfo.LineWidth = 1f;                         // border thickness

            // Add the rectangle to the graph and the graph to the page.
            graph.Shapes.Add(rect);
            page.Paragraphs.Add(graph);

            // Save the PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
