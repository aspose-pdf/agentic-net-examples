// Add Gold Filled Curve without Border to PDF
//
// Demonstrates how to create a PDF, insert a 350×250 graph, and draw a gold‑filled Bézier curve
// with no border using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "GoldFilledNoBorder.pdf";

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a Graph of size 350 × 250 points
            // Position it 50 points from the left and 500 points from the top of the page
            var graph = new Graph(350, 250)
            {
                Left = 50,
                Top = 500
            };

            // Define a cubic Bézier curve (Curve shape) that fits inside the graph
            // Points: start (60,120)  control1 (120,20)  control2 (280,20)  end (340,120)
            var curve = new Curve(new float[] { 60f, 120f, 120f, 20f, 280f, 20f, 340f, 120f });

            // Style the curve: gold fill, no border (transparent stroke, zero line width)
            curve.GraphInfo.FillColor = Color.Gold;
            curve.GraphInfo.Color = Color.Transparent; // no stroke color
            curve.GraphInfo.LineWidth = 0f;             // no border thickness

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
