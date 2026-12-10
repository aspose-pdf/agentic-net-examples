// Create PDF with a Filled Blue Curve
//
// Demonstrates how to generate a PDF, add a 300×300 graph, define a cubic Bezier curve, fill it
// with blue color, and save the document as FilledCurve.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "FilledCurve.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a 300 × 300 graph (double ctor is the non‑obsolete overload)
            Graph graph = new Graph(300.0, 300.0)
            {
                Left = 0,
                Top = 0,
                // Set a solid black border using the BorderInfo constructor
                Border = new BorderInfo(BorderSide.All, 1f, Aspose.Pdf.Color.Black)
            };

            // Define a cubic Bezier curve.
            // The array contains: startX, startY, ctrl1X, ctrl1Y, ctrl2X, ctrl2Y, endX, endY
            Curve curve = new Curve(new float[] { 50f, 250f, 150f, 50f, 150f, 50f, 250f, 250f });
            // Styling is performed via the shape's GraphInfo object
            curve.GraphInfo.FillColor = Aspose.Pdf.Color.Blue;          // fill
            curve.GraphInfo.Color = Aspose.Pdf.Color.DarkBlue;         // stroke (border)
            curve.GraphInfo.LineWidth = 0.5f;                           // border width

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
