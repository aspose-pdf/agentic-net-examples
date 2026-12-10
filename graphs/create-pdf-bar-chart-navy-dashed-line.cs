// Create PDF with Bar Chart and Navy Dashed Line
//
// The example demonstrates how to generate a PDF, add a 300×300 bar chart using the Graph class,
// and draw a navy colored dashed line with a 12‑4 dash pattern.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;
using DrawRect = Aspose.Pdf.Drawing.Rectangle; // alias to avoid System.Drawing conflict

class Program
{
    static void Main()
    {
        const string outputPath = "NavyDashLine124.pdf";

        using (var doc = new Document())
        {
            // Add a page
            var page = doc.Pages.Add();

            // -------------------------------------------------
            // Create a 300 × 300 graph (used as a simple bar chart)
            // -------------------------------------------------
            var graph = new Graph(300, 300)
            {
                Left = 50,               // distance from the left side of the page
                Top = 500,               // distance from the bottom of the page
                Title = new TextFragment("Sample Bar Chart")
            };

            // Simple data: 10, 20, 30
            float barWidth = 40f;
            float spacing = 20f;
            float maxValue = 30f;
            float scale = 200f / maxValue; // scale values to fit inside the graph height (leaving a margin)
            float startX = 30f;            // left margin inside the graph
            float baseY = 30f;             // bottom margin inside the graph

            // Bar 1 (value = 10)
            var bar1 = new DrawRect(startX, baseY, barWidth, 10f * scale);
            bar1.GraphInfo.Color = Color.Blue;          // stroke color
            bar1.GraphInfo.FillColor = Color.LightBlue; // fill color
            graph.Shapes.Add(bar1);

            // Bar 2 (value = 20)
            var bar2 = new DrawRect(startX + barWidth + spacing, baseY, barWidth, 20f * scale);
            bar2.GraphInfo.Color = Color.Green;
            bar2.GraphInfo.FillColor = Color.LightGreen;
            graph.Shapes.Add(bar2);

            // Bar 3 (value = 30)
            var bar3 = new DrawRect(startX + 2 * (barWidth + spacing), baseY, barWidth, 30f * scale);
            bar3.GraphInfo.Color = Color.Red;
            bar3.GraphInfo.FillColor = Color.Pink;
            graph.Shapes.Add(bar3);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // -------------------------------------------------
            // Insert a navy line with dash pattern 12 4
            // -------------------------------------------------
            // The line is drawn on a separate Graph that spans the whole page.
            var lineGraph = new Graph(page.PageInfo.Width, page.PageInfo.Height);
            var navyLine = new Line(new float[] { 100f, 400f, 400f, 400f });
            navyLine.GraphInfo.Color = Color.Navy;
            navyLine.GraphInfo.LineWidth = 1f;
            navyLine.GraphInfo.DashArray = new int[] { 12, 4 }; // dash length 12, gap 4
            lineGraph.Shapes.Add(navyLine);
            page.Paragraphs.Add(lineGraph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
