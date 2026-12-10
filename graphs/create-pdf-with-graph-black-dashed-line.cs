// Create PDF with Graph and Black Dashed Line
//
// Demonstrates how to create a PDF, add a 450×350 graph, draw a black line with dash phase 0, and
// save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "BlackLinePhase0.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // Create a graph container of size 450 × 350 points
            // -------------------------------------------------
            Graph graph = new Graph(450, 350);

            // -------------------------------------------------
            // Add a black line with dash phase 0
            // -------------------------------------------------
            // Line coordinates are relative to the graph (origin at lower‑left)
            Line line = new Line(new float[] { 50, 175, 400, 175 });
            line.GraphInfo = new GraphInfo
            {
                Color = Color.Black,          // stroke color
                LineWidth = 2,                // thickness
                DashArray = new int[] { 5, 3 }, // 5 units dash, 3 units gap
                DashPhase = 0                 // dash phase 0 as required
            };

            // Add the line to the graph and the graph to the page
            graph.Shapes.Add(line);
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to {outputPath}");
    }
}
