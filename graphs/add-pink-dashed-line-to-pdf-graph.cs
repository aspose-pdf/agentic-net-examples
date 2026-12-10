// Add Pink Dashed Line to PDF Graph
//
// This example shows how to create a PDF, add a 400×300 graph, draw a pink line with a 2‑4 dash
// pattern inside the graph, and save the file as PinkDashLine.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "PinkDashLine.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph container of size 400×300.
            Graph graph = new Graph(400, 300)
            {
                // Position the graph on the page (left, top).
                Left = 50,
                Top = 500
            };

            // Create a pink dashed line (dash pattern 2 4) across the graph.
            // Coordinates are relative to the graph (origin at bottom‑left of the graph).
            Line pinkLine = new Line(new float[] { 0, 150, 400, 150 });
            pinkLine.GraphInfo.Color = Color.FromRgb(1.0, 0.75, 0.8); // pink
            pinkLine.GraphInfo.LineWidth = 2;
            pinkLine.GraphInfo.DashArray = new int[] { 2, 4 };

            // Add the line to the graph.
            graph.Shapes.Add(pinkLine);

            // Add the graph to the page.
            page.Paragraphs.Add(graph);

            // Save the PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
