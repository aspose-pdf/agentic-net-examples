// Create PDF with Custom Blue Bézier Curve Graph
//
// Demonstrates how to generate a PDF, add a 450 × 250 graph, draw a blue cubic Bézier curve with
// custom coordinates, and save the document as a PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "BlueCurveCustom.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 450 × 250 and position it on the page
            // Use the double‑based constructor to avoid the obsolete warning
            Graph graph = new Graph(450.0, 250.0)
            {
                Left = 50.0,   // lower‑left X coordinate on the page
                Top  = 500.0   // lower‑left Y coordinate on the page (origin is bottom‑left)
            };

            // Define the blue curve – a cubic Bézier curve requires exactly 8 values
            // (x0, y0, x1, y1, x2, y2, x3, y3)
            float[] curvePoints = new float[]
            {
                0f,   0f,    // start point (relative to the graph area)
                150f, 200f,  // first control point
                300f, 200f,  // second control point
                450f, 0f     // end point
            };

            Curve blueCurve = new Curve(curvePoints);
            // Styling is done through GraphInfo
            blueCurve.GraphInfo.Color = Color.Blue;
            blueCurve.GraphInfo.LineWidth = 2f;

            // Add the curve to the graph and the graph to the page
            graph.Shapes.Add(blueCurve);
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
