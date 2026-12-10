// Create a Cyan Curve with Border in PDF
//
// Shows how to add a 300×350 Graph with a black border to a PDF page, draw a cyan Bezier curve
// inside it, and save the result as a PDF file.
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
        const string outputPath = "CyanCurveBorder.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 300×350 with a black border
            var graph = new Graph(300.0, 350.0)
            {
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // Define a cyan curve. Curve constructor expects 8 values (4 points: start, 2 control points, end).
            var curve = new Curve(new float[]
            {
                20f, 300f,   // start point
                150f, 50f,   // first control point
                280f, 300f,  // second control point
                300f, 20f    // end point
            });
            curve.GraphInfo.Color = Color.Cyan;
            curve.GraphInfo.LineWidth = 2f;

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