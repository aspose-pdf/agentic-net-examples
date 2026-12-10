// Create PDF with Graph and Red Dashed Line
//
// Shows how to generate a PDF, add a 300 × 250 graph container, and draw a red dashed line (dash
// pattern 25 on, 5 off) using Aspose.Pdf.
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
        const string outputPath = "RedDashLine255.pdf";

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a page
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // 1) Create a 300 × 250 graph (Graph container)
            // -------------------------------------------------
            // Position the graph at (50, 500) – lower‑left corner of the graph
            var graph = new Graph(300, 250)
            {
                Left = 50,
                Top = 500,
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black),
                Title = new TextFragment("Sample Graph")
            };

            // Simple poly‑line representing a data series (10,20) – (30,60) – (50,40)
            var dataLine = new Line(new float[] { 10, 20, 30, 60, 50, 40 })
            {
                GraphInfo = new GraphInfo
                {
                    Color = Color.Blue,
                    LineWidth = 2
                }
            };
            graph.Shapes.Add(dataLine);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // -------------------------------------------------
            // 2) Add a red dashed line (dash pattern: 25 on, 5 off)
            // -------------------------------------------------
            // The Line shape must be placed inside a Graph container.
            var lineGraph = new Graph(500, 500) { Left = 0, Top = 0 };
            var redDashedLine = new Line(new float[] { 100, 400, 400, 400 })
            {
                GraphInfo = new GraphInfo
                {
                    Color = Color.Red,
                    LineWidth = 2,
                    DashArray = new int[] { 25, 5 }
                }
            };
            lineGraph.Shapes.Add(redDashedLine);
            page.Paragraphs.Add(lineGraph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
