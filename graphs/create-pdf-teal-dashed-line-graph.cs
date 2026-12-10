// Create PDF with Teal Dashed Line in Graph
//
// Shows how to generate a PDF, add a 250 × 300 graph, draw a teal line with a dash phase of 26
// inside the graph, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "TealDashPhase26Line.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // Add a 250 × 300 graph (used as a placeholder for a chart)
            // -------------------------------------------------
            var graph = new Graph(250, 300)
            {
                // Position the graph on the page (optional)
                Left = 50,
                Top = 500
            };

            // -------------------------------------------------
            // Add a teal line with dash phase 26 inside the graph
            // -------------------------------------------------
            var line = new Line(new float[] { 10f, 150f, 240f, 150f })
            {
                GraphInfo =
                {
                    Color = Color.Teal,
                    LineWidth = 2f,
                    DashArray = new int[] { 5, 5 },   // 5 points on, 5 points off
                    DashPhase = 26                     // start 26 points into the pattern
                }
            };

            // Add the line to the graph's shape collection
            graph.Shapes.Add(line);

            // Add the graph (which now contains the line) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to {outputPath}");
    }
}
