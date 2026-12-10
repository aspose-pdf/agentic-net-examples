// Add Green Dashed Line to PDF Graph
//
// Creates a PDF document, adds a 400 × 250 graph, draws a green dashed line with a dash phase of 1,
// and saves the file as GreenDashedLine.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "GreenDashedLine.pdf";

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a graph (acts as a chart) with size 400 × 250
            // Position: lower‑left corner at (50, 500) on the page
            var graph = new Graph(400f, 250f)
            {
                Left = 50f,
                Top = 500f
            };

            // Example of a very simple chart – draw X and Y axes
            var xAxis = new Line(new float[] { 0f, 0f, 400f, 0f });
            xAxis.GraphInfo.Color = Color.Black;
            var yAxis = new Line(new float[] { 0f, 0f, 0f, 250f });
            yAxis.GraphInfo.Color = Color.Black;
            graph.Shapes.Add(xAxis);
            graph.Shapes.Add(yAxis);

            // Add a green dashed line with dash phase 1
            var greenLine = new Line(new float[] { 100f, 100f, 400f, 100f });
            greenLine.GraphInfo.Color = Color.Green;
            greenLine.GraphInfo.LineWidth = 2f;
            greenLine.GraphInfo.DashArray = new int[] { 5, 3 }; // 5‑pt dash, 3‑pt gap
            greenLine.GraphInfo.DashPhase = 1;               // start 1 point into the pattern
            graph.Shapes.Add(greenLine);

            // Place the graph on the page
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
