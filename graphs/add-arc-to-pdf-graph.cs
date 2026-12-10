// Create an Arc Shape in a PDF
//
// Shows how to generate a PDF, add a Graph, draw an Arc with specified center, radius, start and
// sweep angles, and save the document.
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
        const string outputPath = "arc_output.pdf";

        using (var doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a Graph – the only available constructors are Graph(float width, float height)
            // Position it at the origin of the page (Left = 0, Top = 0)
            var graph = new Graph(500f, 500f)
            {
                Left = 0,
                Top = 0
            };

            // Create the Arc shape. Constructor signature:
            // Arc(float centerX, float centerY, float radius, float startAngleDeg, float sweepAngleDeg)
            var arc = new Arc(200f, 200f, 100f, 0f, 180f);
            // Set stroke colour (fill is optional for an open arc)
            arc.GraphInfo.Color = Color.Black;

            // Add the arc to the graph's shape collection
            graph.Shapes.Add(arc);

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Save the PDF to disk
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with arc saved to '{outputPath}'.");
    }
}
