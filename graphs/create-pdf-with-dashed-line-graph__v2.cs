// Create PDF with Dashed Line Graph
//
// Demonstrates how to generate a PDF, add a 500 × 300 graph, draw a horizontal line with a dash
// pattern of 2 on / 1 off, and save the document as Dash21Line.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a graph of size 500 × 300 (use double ctor as the float ctor is obsolete)
            Graph graph = new Graph(500.0, 300.0);
            // Optional positioning – top‑left corner of the page
            graph.Left = 0f;
            graph.Top = 0f;

            // Create a horizontal line across the graph (centered vertically at y = 150)
            Line line = new Line(new float[] { 0f, 150f, 500f, 150f });

            // Configure the line appearance via its GraphInfo
            line.GraphInfo.Color = Color.Black;          // stroke colour
            line.GraphInfo.LineWidth = 1f;               // stroke width
            line.GraphInfo.DashArray = new int[] { 2, 1 }; // dash pattern: 2 units on, 1 unit off
            line.GraphInfo.DashPhase = 0;                // start offset (optional)

            // Add the line to the graph's shape collection
            graph.Shapes.Add(line);

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Save the PDF as Dash21Line.pdf
            doc.Save("Dash21Line.pdf");
        }
    }
}
