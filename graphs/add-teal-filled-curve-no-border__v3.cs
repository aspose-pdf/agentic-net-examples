// Add a Teal Filled Curve without Border to a 250×350 Graph
//
// Demonstrates how to create a 250×350 graph in a PDF, insert a teal‑filled Bezier curve without a
// stroke, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "TealFilledNoBorder2.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 250×350 points
            Graph graph = new Graph(250, 350)
            {
                // Position the graph on the page (optional)
                Left = 50,
                Top = 50,
                // Remove the graph border
                Border = new BorderInfo(BorderSide.All, 0f)
            };

            // Define a curve (Bezier) inside the graph
            // Points are expressed as X,Y pairs in the graph coordinate system
            float[] curvePoints = new float[]
            {
                20, 300,   // start point
                60, 100,   // first control point
                180, 200,  // second control point
                230, 20    // end point
            };
            Curve curve = new Curve(curvePoints);

            // Fill the curve with teal and remove its border (stroke)
            curve.GraphInfo.FillColor = Color.Teal;
            curve.GraphInfo.Color = Color.Transparent; // no stroke color
            curve.GraphInfo.LineWidth = 0f;               // no stroke width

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
