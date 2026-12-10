// Add Magenta Filled Curve without Border to a PDF Graph
//
// Demonstrates how to create a 350×250 graph in a PDF, insert a magenta filled Bezier curve with no
// border, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "MagentaFilledNoBorder.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 350×250 points.
            // The Graph constructor expects double values.
            var graph = new Graph(350.0, 250.0)
            {
                // Position the graph on the page using Left/Top (no Position class).
                Left = 50,
                Top = 500
            };

            // Define a closed curve (Bezier) using a float array.
            // The last point repeats the first one to close the shape.
            var curve = new Curve(new float[]
            {
                50f, 200f,   // start point
                150f, 50f,   // control point 1
                250f, 200f,  // control point 2
                50f, 200f    // end point (same as start to close)
            });

            // Appearance: magenta fill, no border (transparent stroke, zero width).
            curve.GraphInfo = new GraphInfo
            {
                FillColor = Color.Magenta,
                Color = Color.Transparent,
                LineWidth = 0
            };

            // Add the curve to the graph's shape collection.
            graph.Shapes.Add(curve);

            // Add the graph to the page.
            page.Paragraphs.Add(graph);

            // Save the PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
