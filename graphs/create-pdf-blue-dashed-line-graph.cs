// Create PDF with Blue Dashed Line in Graph
//
// Shows how to generate a PDF, add a 400 × 250 graph, draw a blue dashed line with dash phase 2
// inside the graph, and save the file.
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
        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // Create a graph (400 × 250) that will act as a placeholder chart
            // -------------------------------------------------
            var graph = new Graph(400, 250)
            {
                Left = 50,               // position from the left edge of the page
                Top = 500,               // position from the bottom edge of the page
                Title = new TextFragment("Sample Chart")
            };

            // -------------------------------------------------
            // Add a blue dashed line (dash phase = 2) inside the graph
            // -------------------------------------------------
            // Coordinates are relative to the graph's own coordinate system (0,0 is bottom‑left of the graph)
            var line = new Line(new float[] { 100, 125, 300, 125 })
            {
                GraphInfo = new GraphInfo
                {
                    Color = Color.Blue,
                    LineWidth = 2,
                    DashArray = new int[] { 5, 5 },   // 5 points on, 5 points off
                    DashPhase = 2                     // start 2 points into the dash pattern
                }
            };

            // Add the line to the graph's shape collection
            graph.Shapes.Add(line);

            // Add the graph (with the line) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save("BlueDashPhase2Line.pdf");
        }

        Console.WriteLine("PDF created: BlueDashPhase2Line.pdf");
    }
}
