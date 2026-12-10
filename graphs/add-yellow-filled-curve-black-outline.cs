// Add Yellow Filled Curve with Black Outline to PDF
//
// Demonstrates creating a PDF, adding a 400×300 graph, drawing a Bezier curve filled with yellow
// and outlined in black, and saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        // Create a new PDF document
        using (var pdf = new Document())
        {
            // Add a page to the document
            Page page = pdf.Pages.Add();

            // Create a graph with width=400 and height=300 using the double constructor
            var graph = new Graph(400.0, 300.0)
            {
                // Optional: remove margins so the graph occupies the full area
                Margin = new MarginInfo(0, 0, 0, 0)
            };

            // Define a Bezier curve – the constructor expects a float[] of points.
            // The array contains: startX, startY, controlX, controlY, endX, endY, (optional) endX, endY.
            // Adding the end point twice closes the shape, allowing a fill.
            float[] curvePoints = new float[] { 50f, 250f, 200f, 50f, 350f, 250f, 350f, 250f };
            var curve = new Curve(curvePoints);

            // Styling is performed via the shape's GraphInfo object.
            curve.GraphInfo.Color = Color.Black;          // outline (stroke) color
            curve.GraphInfo.FillColor = Color.Yellow;     // fill color
            curve.GraphInfo.LineWidth = 2f;               // optional outline thickness

            // Add the curve to the graph
            graph.Shapes.Add(curve);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file
            pdf.Save("YellowFilledCurveBlackOutline.pdf");
        }
    }
}
