// Create PDF with Colored Arcs
//
// Demonstrates how to create a Graph, add multiple Arc shapes with different start angles and
// colors, and save the result as a PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "arcs.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a Graph of size 500x500. Position it at the page origin.
            var graph = new Graph(500, 500)
            {
                Left = 0,
                Top = 0,
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // First Arc – start angle 0°, sweep 120°
            var arc1 = new Arc(150, 250, 100, 0, 120);
            arc1.GraphInfo.Color = Color.Blue;
            graph.Shapes.Add(arc1);

            // Second Arc – start angle 120°, sweep 120°
            var arc2 = new Arc(350, 250, 100, 120, 120);
            arc2.GraphInfo.Color = Color.Green;
            graph.Shapes.Add(arc2);

            // Third Arc – start angle 240°, sweep 120°
            var arc3 = new Arc(250, 150, 100, 240, 120);
            arc3.GraphInfo.Color = Color.Red;
            graph.Shapes.Add(arc3);

            // Add the graph to the page and save.
            page.Paragraphs.Add(graph);
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with arcs saved to '{outputPath}'.");
    }
}
