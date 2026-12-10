// Add Teal Filled Curve without Border to PDF Graph
//
// Demonstrates how to create a PDF, add a 400×250 graph, draw a curve filled with teal color and no
// border, and save the document.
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
        const string outputPath = "TealFilledNoBorder.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 400 × 250 points
            var graph = new Graph(400.0, 250.0)
            {
                Left = 0,
                Top = 0
            };

            // Curve constructor requires exactly 8 float values (start point, two control points, end point)
            var curve = new Curve(new float[]
            {
                50, 200,   // start point
                150, 50,   // first control point
                250, 180,  // second control point
                350, 70    // end point
            });

            // Apply teal fill (RGB values normalized to 0‑1) and make the border transparent
            curve.GraphInfo.FillColor = Color.FromRgb(0.0, 128.0 / 255.0, 128.0 / 255.0); // teal
            curve.GraphInfo.Color = Color.Transparent; // no border

            // Add the curve to the graph and the graph to the page
            graph.Shapes.Add(curve);
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}