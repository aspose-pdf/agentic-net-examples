// Add Red Filled Curve with Border to PDF
//
// Demonstrates how to create a PDF, insert a 500×400 graph, apply a black border, and draw a red
// filled Bezier curve inside the graph.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "RedFilledCurveBorder.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a Graph of size 500 × 400
            Graph graph = new Graph(500, 400)
            {
                // Position the graph on the page (lower‑left corner at (50, 500))
                Left = 50,
                Top = 500,
                // Apply a black border of 1 point thickness
                Border = new BorderInfo(BorderSide.All, 1, Color.Black)
            };

            // Create a red filled curve (closed Bezier shape)
            // Position array: x1, y1, x2, y2, x3, y3, x4, y4 (last point repeats first to close)
            Curve curve = new Curve(new float[] { 100, 100, 200, 300, 300, 100, 100, 100 });
            curve.GraphInfo.FillColor = Color.Red;   // Fill colour
            curve.GraphInfo.Color = Color.Red;       // Stroke colour
            curve.GraphInfo.LineWidth = 1;           // Stroke width

            // Add the curve to the graph
            graph.Shapes.Add(curve);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
