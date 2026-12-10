// Create PDF with Graph and Silver Dashed Line
//
// The example generates a PDF document, adds a 300×350 graph containing axes, three colored bars,
// and a silver dashed line with a 22‑11 dash pattern, then saves it as SilverDashLine2211.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "SilverDashLine2211.pdf";

        using (var doc = new Document())
        {
            // Add a page
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // 1. Create a 300 × 350 graph (hand‑drawn chart)
            // -------------------------------------------------
            // Use the double‑based constructor (Graph(float,float) is obsolete)
            var graph = new Graph(300.0, 350.0)
            {
                // Position the graph on the page (left = 50, top = 500 points from the top edge)
                Left = 50,
                Top = 500
            };

            // Simple X and Y axes
            var xAxis = new Line(new float[] { 0f, 0f, 300f, 0f });
            xAxis.GraphInfo.Color = Color.Black;
            graph.Shapes.Add(xAxis);

            var yAxis = new Line(new float[] { 0f, 0f, 0f, 350f });
            yAxis.GraphInfo.Color = Color.Black;
            graph.Shapes.Add(yAxis);

            // Sample column series (three bars)
            // Fully qualify the drawing rectangle to avoid ambiguity with Aspose.Pdf.Rectangle
            Aspose.Pdf.Drawing.Rectangle bar1 = new Aspose.Pdf.Drawing.Rectangle(30f, 0f, 40f, 200f);
            bar1.GraphInfo.FillColor = Color.Blue;
            graph.Shapes.Add(bar1);

            Aspose.Pdf.Drawing.Rectangle bar2 = new Aspose.Pdf.Drawing.Rectangle(100f, 0f, 40f, 250f);
            bar2.GraphInfo.FillColor = Color.Green;
            graph.Shapes.Add(bar2);

            Aspose.Pdf.Drawing.Rectangle bar3 = new Aspose.Pdf.Drawing.Rectangle(170f, 0f, 40f, 150f);
            bar3.GraphInfo.FillColor = Color.Red;
            graph.Shapes.Add(bar3);

            // -------------------------------------------------
            // 2. Add a silver dashed line (dash pattern 22 11)
            // -------------------------------------------------
            var dashLine = new Line(new float[] { 0f, 300f, 300f, 300f });
            dashLine.GraphInfo.Color = Color.Silver;          // stroke colour
            dashLine.GraphInfo.LineWidth = 1f;                // line thickness
            dashLine.GraphInfo.DashArray = new int[] { 22, 11 }; // dash pattern
            graph.Shapes.Add(dashLine);

            // Add the graph (which now contains the bars, axes and dashed line) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}
