// Create PDF with Yellow Filled Curve
//
// Shows how to generate a PDF, add a 600×400 graph, draw a closed Bezier curve, fill it with
// yellow, and save the file.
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
        using (Document pdf = new Document())
        {
            // Add a blank page
            Page page = pdf.Pages.Add();

            // Create a graph of size 600x400 (constructor expects double values)
            Graph graph = new Graph(600.0, 400.0)
            {
                // Position the graph – lower‑left corner at (0,0)
                Left = 0,
                Top = 0
            };

            // Define a Bezier curve and close it by repeating the start point so it can be filled
            // Curve constructor takes a flat float array: startX, startY, ctrl1X, ctrl1Y, ctrl2X, ctrl2Y, endX, endY
            Curve curve = new Curve(new float[] { 100f, 100f, 200f, 300f, 300f, 100f, 100f, 100f });
            // Styling is done via GraphInfo
            curve.GraphInfo.FillColor = Color.Yellow; // fill with yellow
            curve.GraphInfo.Color = Color.Black;      // optional stroke color

            // Add the curve to the graph
            graph.Shapes.Add(curve);

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Save the PDF
            pdf.Save("YellowFilledCurve.pdf");
        }

        Console.WriteLine("PDF with yellow filled curve saved as 'YellowFilledCurve.pdf'.");
    }
}
