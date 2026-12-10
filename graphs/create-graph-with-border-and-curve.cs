// Create Graph with Border and Curve in PDF
//
// Demonstrates how to generate a PDF, add a 500×200 graph with a solid black border and a blue
// Bézier curve, and save it as GraphBorderCurve.pdf.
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
        const string outputPath = "GraphBorderCurve.pdf";

        // Ensure the output directory exists (Path.GetDirectoryName returns null when there is no directory part)
        string outputDir = System.IO.Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a graph of size 500 × 200 points
            Graph graph = new Graph(500.0, 200.0);

            // Solid black border around the graph
            graph.Border = new BorderInfo(BorderSide.All, 1f, Aspose.Pdf.Color.Black);

            // Curve – the position array must contain exactly 8 values (start point, two control points, end point)
            Curve curve = new Curve(new float[]
            {
                0f,   100f,   // start point (x0, y0)
                125f,   0f,   // first control point (x1, y1)
                250f, 100f,   // second control point (x2, y2)
                500f, 100f    // end point (x3, y3)
            });
            curve.GraphInfo.Color = Aspose.Pdf.Color.Blue;
            curve.GraphInfo.LineWidth = 2f;

            // Add the curve to the graph
            graph.Shapes.Add(curve);

            // Position the graph on the page
            graph.Left = 50f;
            graph.Top = 600f;

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
