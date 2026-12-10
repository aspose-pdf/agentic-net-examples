// Add Navy Dashed Line to a 250×250 Graph
//
// Demonstrates how to create a 250×250 graph, draw a navy line with a 23‑12 dash pattern, and save
// the result as a PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "NavyDashLine2312.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 250×250 points (double ctor is required)
            var graph = new Graph(250.0, 250.0);

            // Position the graph at the lower‑left corner of the page
            // Graph.Top is measured from the top of the page, so we offset it by page height minus graph height
            graph.Left = 0;
            graph.Top = page.PageInfo.Height - graph.Height;

            // Create a navy line with dash pattern 23 12
            var line = new Line(new float[] { 0, 0, 250, 250 })
            {
                GraphInfo = new GraphInfo
                {
                    Color = Color.FromRgb(0, 0, 0.502), // navy
                    LineWidth = 1,
                    DashArray = new int[] { 23, 12 }
                }
            };

            // Add the line to the graph
            graph.Shapes.Add(line);

            // Attach the graph to the page (graphs are paragraphs)
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
