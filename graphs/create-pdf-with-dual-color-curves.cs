// Create PDF with Dual Color Curves Graph
//
// Shows how to generate a PDF, add a 300×400 graph, draw two curves with different colors, and save
// the file as DualColorCurves.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "DualColorCurves.pdf";

        // Create a new PDF document (ensure proper disposal)
        using (Document doc = new Document())
        {
            // Add a single page to the document
            Page page = doc.Pages.Add();

            // Create a graph of size 300 × 400 points
            Graph graph = new Graph(300.0, 400.0);

            // First curve – red color (requires exactly 8 position values = 4 points)
            Curve curve1 = new Curve(new float[]
            {
                0f, 0f,      // start point
                100f, 200f,  // first control point
                200f, 100f,  // second control point
                300f, 300f   // end point
            })
            {
                GraphInfo = new GraphInfo { Color = Color.Red }
            };
            graph.Shapes.Add(curve1);

            // Second curve – blue color (also 8 position values)
            Curve curve2 = new Curve(new float[]
            {
                0f, 300f,    // start point
                100f, 100f,  // first control point
                200f, 200f,  // second control point
                300f, 0f     // end point
            })
            {
                GraphInfo = new GraphInfo { Color = Color.Blue }
            };
            graph.Shapes.Add(curve2);

            // Add the graph to the page's content
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to {outputPath}");
    }
}
