// Create PDF with Cyan Bezier Curve
//
// Demonstrates how to create a PDF, add a 350 × 300 graph, draw a cyan Bezier curve using custom
// coordinates, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "CyanCurveCustom.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 350 × 300. Position it at (0,0) on the page.
            Graph graph = new Graph(350, 300)
            {
                Left = 0,
                Top = 0,
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // Define a cyan curve using Bezier points (start, control1, control2, end).
            float[] curvePoints = new float[] { 10f, 10f, 100f, 150f, 200f, 80f, 340f, 250f };
            Curve curve = new Curve(curvePoints);
            curve.GraphInfo.Color = Color.Cyan;      // Stroke colour
            curve.GraphInfo.LineWidth = 2f;          // Stroke width

            // Add the curve to the graph.
            graph.Shapes.Add(curve);

            // Place the graph on the page.
            page.Paragraphs.Add(graph);

            // Save the PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
