// Create PDF with Orange Filled Curve and Gray Outline
//
// Demonstrates how to add a 400×250 graph with a border to a PDF, draw a Bezier curve filled with
// orange and outlined in gray, and save the result as a PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "OrangeFilledCurveGrayOutline.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 400×250 points
            Graph graph = new Graph(400.0, 250.0)
            {
                Border = new BorderInfo(BorderSide.All, 1f)
            };

            // Define a Bezier curve (start, control1, control2, end)
            // Points: (0,125) -> (100,0) -> (300,0) -> (400,125)
            Curve curve = new Curve(new float[] { 0f, 125f, 100f, 0f, 300f, 0f, 400f, 125f });
            // Styling via GraphInfo (stroke color, fill color, line width)
            curve.GraphInfo.FillColor = Color.Orange;   // interior fill
            curve.GraphInfo.Color = Color.Gray;        // outline (stroke) color
            curve.GraphInfo.LineWidth = 1f;            // outline thickness

            // Add the curve to the graph
            graph.Shapes.Add(curve);

            // Place the graph on the page
            page.Paragraphs.Add(graph);

            // Save the document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
