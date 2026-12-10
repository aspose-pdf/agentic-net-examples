// Create Gray Filled Graph without Border in PDF
//
// Shows how to generate a PDF, add a 350 × 300 graph, fill it with gray, draw a closed Bezier curve
// without a border, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "GrayFilledNoBorder.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a Graph of size 350 × 300 points
            // Position it so that its lower‑left corner is at (50, 200)
            Graph graph = new Graph(350, 300)
            {
                Left = 50,
                Top  = 200,
                // Fill the whole graph with gray and remove the border
                GraphInfo = new GraphInfo
                {
                    FillColor = Color.Gray,
                    Color     = Color.Transparent,
                    LineWidth = 0
                }
            };

            // Build a closed Bezier curve inside the graph
            // The curve is defined by start point, two control points and end point
            var curve = new Curve(new float[] { 100, 250, 150, 300, 250, 200, 300, 250 })
            {
                GraphInfo = new GraphInfo
                {
                    FillColor = Color.Gray,          // gray fill
                    Color     = Color.Transparent,   // no stroke
                    LineWidth = 0
                }
            };

            // Add the curve to the graph
            graph.Shapes.Add(curve);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
