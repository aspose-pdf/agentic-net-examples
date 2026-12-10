// Create PDF with Green Dashed Line Graph
//
// Demonstrates how to generate a PDF, add a 300×300 graph, draw a green line with a 3‑3 dash
// pattern, and save it as GreenDashLine.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "GreenDashLine.pdf";

        using (var doc = new Document())
        {
            // Add a new page
            Page page = doc.Pages.Add();

            // Create a 300 × 300 graph (use double ctor as the float ctor is obsolete)
            Graph graph = new Graph(300.0, 300.0);

            // Define a green dashed line (dash pattern 3 3)
            Line line = new Line(new float[] { 0f, 0f, 300f, 300f });
            line.GraphInfo.Color = Color.Green;          // stroke colour
            line.GraphInfo.LineWidth = 1f;               // optional, default is 1
            line.GraphInfo.DashArray = new int[] { 3, 3 }; // dash‑gap pattern

            // Add the line to the graph
            graph.Shapes.Add(line);

            // Place the graph on the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
