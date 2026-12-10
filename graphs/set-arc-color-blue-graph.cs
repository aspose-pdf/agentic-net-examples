// Set Arc Color to Blue and Add to Graph in PDF
//
// Demonstrates how to create an Arc shape, set its stroke color to blue via GraphInfo, add it to a
// Graph, and save the PDF document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "arc_graph.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a Graph with only width and height. Position is set via Left/Top.
            Graph graph = new Graph(300f, 300f);
            graph.Left = 100f;
            graph.Top = 100f;
            page.Paragraphs.Add(graph);

            // Arc constructor: Arc(posX, posY, radius, startAngle, sweepAngle) – all floats.
            // Center at (200,200) with radius 50 draws a half‑circle from 0° to 180°.
            Arc arc = new Arc(200f, 200f, 50f, 0f, 180f);
            // Set the stroke colour to blue before adding to the graph.
            arc.GraphInfo.Color = Color.Blue;

            graph.Shapes.Add(arc);

            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved to '{outputPath}'.");
    }
}
