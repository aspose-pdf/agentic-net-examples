// Create PDF with Red Curve Graph
//
// Demonstrates how to generate a PDF, add a 250×400 graph, draw a red Bezier curve on it, and save
// the document as RedCurve.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "RedCurve.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (var doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a graph with width = 250 and height = 400 (use double ctor as the float ctor is obsolete)
            var graph = new Graph(250.0, 400.0)
            {
                // Optional positioning of the graph on the page
                Left = 50,
                Top = 50
            };

            // Define Bezier points for the red curve (start, two control points, end)
            float[] curvePoints = new float[]
            {
                10f, 350f,   // start point
                60f, 300f,   // first control point
                120f, 200f,  // second control point
                180f, 100f   // end point
            };

            // Create the curve shape and style it
            var curve = new Curve(curvePoints);
            curve.GraphInfo.Color = Color.Red;      // stroke colour
            curve.GraphInfo.LineWidth = 2f;         // optional line width

            // Add the curve to the graph's shape collection
            graph.Shapes.Add(curve);

            // Insert the graph into the page's content
            page.Paragraphs.Add(graph);

            // Save the PDF document as RedCurve.pdf
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to {outputPath}");
    }
}
