// Create PDF with Custom Curve Graph
//
// Shows how to generate a PDF, add a 350 × 250 graph, draw a custom Bézier curve using specific
// coordinates, and save the file as CustomCurve.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "CustomCurve.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a graph of size 350 × 250 and position it at (50, 500)
            Graph graph = new Graph(350, 250)
            {
                Left = 50,          // X‑coordinate of the lower‑left corner
                Top = 500,          // Y‑coordinate of the upper‑right corner (origin is bottom‑left)
                Border = new BorderInfo(BorderSide.All, 1, Color.Black)
            };

            // Create a curve shape. The constructor expects an array of points (x1, y1, x2, y2, ...).
            // Here we provide four points that define a cubic Bézier curve.
            Curve curve = new Curve(new float[] { 10, 10, 30, 70, 60, 20, 90, 80 })
            {
                // Styling is done via the GraphInfo property of the shape
                GraphInfo = new GraphInfo
                {
                    Color = Color.Blue,
                    LineWidth = 2
                }
            };

            // Add the curve to the graph
            graph.Shapes.Add(curve);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
