// Add Olive Dashed Line to a PDF Graph
//
// Demonstrates how to create a PDF, add a 350×300 Graph container, draw an olive-colored line with
// a 20‑10 dash pattern, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "OliveDashLine2010.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // 1. Add a 350×300 graph (container for drawing)
            // -------------------------------------------------
            // Graph is a drawing container that can hold shapes like lines, rectangles, etc.
            // Width = 350, Height = 300 (points)
            Graph graph = new Graph(350, 300)
            {
                // Position the graph on the page (optional). Left and Top are measured from the page's lower‑left corner.
                Left = 50,   // 50 points from the left edge of the page
                Top = 400    // 400 points from the bottom edge of the page
            };

            // -------------------------------------------------
            // 2. Insert an olive line with dash pattern 20 10
            // -------------------------------------------------
            // Create a line that spans the width of the graph (from x=0 to x=350) and is placed vertically in the middle (y=150)
            Line oliveLine = new Line(new float[] { 0, 150, 350, 150 });
            // Styling is done via the GraphInfo property of the shape
            oliveLine.GraphInfo = new GraphInfo
            {
                // Olive color (RGB 128,128,0)
                Color = Color.FromArgb(255, 128, 128, 0),
                // Line thickness
                LineWidth = 2,
                // Dash pattern: 20 points on, 10 points off
                DashArray = new int[] { 20, 10 }
            };
            // Add the line to the graph's shape collection
            graph.Shapes.Add(oliveLine);

            // Add the graph (which now contains the line) to the page
            page.Paragraphs.Add(graph);

            // -------------------------------------------------
            // Save the PDF
            // -------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}
