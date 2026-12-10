// Create PDF with Graph and Gold Dashed Line
//
// Shows how to generate a PDF, add a 300 × 350 graph, draw rectangle bars, and insert a gold dashed
// line with a 10‑2 dash pattern, then save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "GoldDashLine102.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a graph container of size 300 × 350 points (use double overload)
            Graph graph = new Graph(300.0, 350.0);

            // ------------------------------------------------------------
            // Simulate a simple column chart using rectangles (bars)
            // ------------------------------------------------------------
            // Bar 1
            var bar1 = new Aspose.Pdf.Drawing.Rectangle(30f, 50f, 40f, 200f);
            bar1.GraphInfo.FillColor = Color.FromRgb(0.2, 0.6, 0.9); // light blue fill
            bar1.GraphInfo.Color = Color.Transparent; // no stroke
            graph.Shapes.Add(bar1);

            // Bar 2
            var bar2 = new Aspose.Pdf.Drawing.Rectangle(90f, 50f, 40f, 150f);
            bar2.GraphInfo.FillColor = Color.FromRgb(0.2, 0.8, 0.4);
            bar2.GraphInfo.Color = Color.Transparent;
            graph.Shapes.Add(bar2);

            // Bar 3
            var bar3 = new Aspose.Pdf.Drawing.Rectangle(150f, 50f, 40f, 180f);
            bar3.GraphInfo.FillColor = Color.FromRgb(0.9, 0.5, 0.2);
            bar3.GraphInfo.Color = Color.Transparent;
            graph.Shapes.Add(bar3);

            // ------------------------------------------------------------
            // Add a gold dashed line (dash pattern 10 2)
            // ------------------------------------------------------------
            // Line from (20,300) to (280,300) inside the graph coordinate space
            var goldLine = new Line(new float[] { 20f, 300f, 280f, 300f })
            {
                GraphInfo = new GraphInfo
                {
                    Color = Color.FromRgb(1.0, 0.843, 0.0), // gold color
                    LineWidth = 2,
                    DashArray = new int[] { 10, 2 }
                }
            };
            graph.Shapes.Add(goldLine);

            // Add the graph (which now contains bars and the line) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
