// Add Magenta Filled Curve without Border to PDF
//
// Demonstrates how to create a PDF, add a 300×250 graph, and draw a magenta‑filled Bézier curve
// with no border using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "MagentaFilledNoBorder.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 300 × 250. Use the double‑precision constructor as the float overload is obsolete.
            Graph graph = new Graph(300.0, 250.0)
            {
                // Optional positioning – place the graph a little away from the page edges.
                Left = 50,
                Top = page.PageInfo.Height - 250 - 50 // top margin
            };

            // Define a cubic Bézier curve. The constructor requires a float[] containing the points
            // (startX, startY, control1X, control1Y, control2X, control2Y, endX, endY).
            Curve curve = new Curve(new float[] { 20f, 200f, 120f, 50f, 180f, 350f, 260f, 200f });

            // Fill the interior with magenta.
            curve.GraphInfo.FillColor = Color.Magenta;
            // Remove the border by making the stroke transparent and setting line width to zero.
            curve.GraphInfo.Color = Color.Transparent;
            curve.GraphInfo.LineWidth = 0f;

            // Add the curve to the graph's shape collection.
            graph.Shapes.Add(curve);

            // Add the graph to the page.
            page.Paragraphs.Add(graph);

            // Save the document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
