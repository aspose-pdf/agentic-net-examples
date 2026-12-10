// Create PDF with Coral Dashed Line in Graph
//
// The example creates a PDF document, adds a 350×300 graph, draws a coral‑colored line with a dash
// pattern of 24 on / 8 off, and saves the file as CoralDashLine248.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "CoralDashLine248.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 350 × 300 points.
            // Use the double‑based constructor (Graph(double width, double height)).
            Graph graph = new Graph(350.0, 300.0)
            {
                // Position the graph on the page (optional).
                Left = 50,
                Top  = 500
            };

            // Create a coral coloured line with dash pattern 24 8.
            // The Line constructor expects a float array: {x1, y1, x2, y2}.
            Line coralLine = new Line(new float[] { 0f, 0f, 350f, 0f })
            {
                GraphInfo = new GraphInfo
                {
                    Color      = Color.Coral,
                    LineWidth  = 1,
                    DashArray  = new int[] { 24, 8 }, // 24 units on, 8 units off
                    DashPhase  = 0
                }
            };

            // Add the line to the graph, then add the graph to the page.
            graph.Shapes.Add(coralLine);
            page.Paragraphs.Add(graph);

            // Save the PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}
