// Add Magenta Curve to PDF Graph
//
// Demonstrates how to create a PDF, insert a 300×300 graph, draw a magenta curve using custom
// coordinates, and save the document as a PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "MagentaCurveCustom.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a 300 × 300 graph positioned at (50, 500) on the page
            Graph graph = new Graph(300, 300)
            {
                Left = 50,
                Top = 500,
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // Define a magenta curve using the custom coordinates
            // The Curve shape expects Bezier points; for a simple poly‑line we can use a Line shape.
            // Here we use a Line shape to connect the points, which visually appears as a curve.
            float[] points = new float[]
            {
                0,   0,
                50,  80,
                100, 150,
                150, 120,
                200, 200,
                250, 180,
                300, 250
            };
            Line magentaCurve = new Line(points)
            {
                GraphInfo =
                {
                    Color = Color.Magenta,
                    LineWidth = 2f
                }
            };

            // Add the curve to the graph
            graph.Shapes.Add(magentaCurve);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
