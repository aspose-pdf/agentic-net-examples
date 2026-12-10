// Add Teal Filled Curve without Border to PDF Graph
//
// Demonstrates creating a 250×300 graph, adding a cubic Bezier curve filled with teal color,
// removing its border, and saving the result as a PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "TealFilledNoBorder.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 250×300 points (double ctor is required)
            Graph graph = new Graph(250.0, 300.0);

            // Define the points for the cubic Bezier curve (exactly 8 values: start, control1, control2, end)
            float[] curvePoints = new float[]
            {
                20f, 250f,   // start point
                70f, 150f,   // first control point
                120f, 200f,  // second control point
                170f, 100f   // end point
            };

            // Create the curve shape
            Curve curve = new Curve(curvePoints);
            // Fill with teal
            curve.GraphInfo.FillColor = Color.Teal;
            // Remove the border (stroke) by making it transparent and zero width
            curve.GraphInfo.Color = Color.Transparent;
            curve.GraphInfo.LineWidth = 0f;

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
