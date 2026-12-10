// Add Pink Filled Curve with Gray Outline to PDF
//
// Demonstrates how to create a PDF, insert a graph of size 250 × 350 points, and draw a Bezier
// curve filled with pink color and outlined in gray.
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
        const string outputPath = "PinkFilledCurveGrayOutline.pdf";

        using (var doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a graph of size 250 × 350 points (use double ctor as the float ctor is obsolete)
            var graph = new Graph(250.0, 350.0)
            {
                // Optional positioning of the graph on the page
                Left = 50,
                Top = 50
            };

            // Define a Bezier curve. The Curve constructor expects an array of points
            // in the order: startX, startY, control1X, control1Y, control2X, control2Y, endX, endY
            var curve = new Curve(new float[] { 20f, 300f, 100f, 50f, 200f, 300f, 250f, 300f });

            // Styling – fill (pink) and outline (gray)
            curve.GraphInfo.FillColor = Color.FromRgb(1.0, 0.75, 0.8); // pink
            curve.GraphInfo.Color = Color.Gray;                     // gray outline
            curve.GraphInfo.LineWidth = 1f;

            // Add the curve to the graph
            graph.Shapes.Add(curve);

            // Insert the graph into the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
