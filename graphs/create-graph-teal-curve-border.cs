// Create a 300×300 Graph with Teal Curve and Border
//
// Shows how to add a 300×300 graph with a black border to a PDF page, draw a custom teal curve
// inside the graph, and save the document as a PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "TealCurveCustomBorder.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a 300×300 graph (use double ctor as the float overload is obsolete)
            var graph = new Graph(300.0, 300.0)
            {
                // BorderInfo replaces the old Border class
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // Define points for a teal curve: start, control1, control2, end
            float[] curvePoints = new float[]
            {
                20f, 280f,   // start point
                150f, 20f,   // first control point
                150f, 20f,   // second control point (duplicate to emulate a quadratic curve)
                280f, 280f   // end point
            };

            // Create the curve shape and style it
            var curve = new Curve(curvePoints);
            curve.GraphInfo.Color = Color.FromRgb(0.0, 0.5, 0.5); // teal (RGB 0,128,128) – values are 0‑1 range
            curve.GraphInfo.LineWidth = 2f; // optional line thickness

            // Add the curve to the graph's shape collection
            graph.Shapes.Add(curve);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
