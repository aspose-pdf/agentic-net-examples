// Create a 400×300 Graph with Cyan Filled Curve and Black Outline
//
// Demonstrates adding a 400×300 Graph to a PDF, drawing a Bezier curve filled with cyan and
// outlined in black, and saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "CyanFilledCurveBlackOutline2.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page
            Page page = doc.Pages.Add();

            // Create a graph of size 400×300 points (use double ctor as the float overload is obsolete)
            Graph graph = new Graph(400.0, 300.0)
            {
                // Position the graph on the page (Left/Top are measured from the bottom‑left corner of the page)
                Left = 50,
                Top  = 500
            };

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Define Bezier points that form the curve (Curve expects exactly 8 float values: start point, two control points, end point)
            float[] bezierPoints = new float[]
            {
                0f,   0f,   // start point
                100f, 200f, // first control point
                200f, 100f, // second control point
                300f, 0f    // end point
            };

            // Create the curve shape
            Curve curve = new Curve(bezierPoints);
            // Styling is done via the shape's GraphInfo
            curve.GraphInfo.FillColor = Color.Cyan;   // cyan fill
            curve.GraphInfo.Color    = Color.Black;  // black outline
            curve.GraphInfo.LineWidth = 1f;          // outline thickness

            // Add the curve to the graph's shape collection
            graph.Shapes.Add(curve);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
