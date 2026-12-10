// Add Graph with Border and Blue Line to PDF
//
// Demonstrates how to create a PDF, insert a 300×500 graph, apply a black border, draw a horizontal
// blue line, and save the document as BlueLineBorder.pdf.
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
        const string outputPath = "BlueLineBorder.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph with width = 300 and height = 500 (use double as required)
            var graph = new Graph(300.0, 500.0)
            {
                // Optional positioning on the page
                Left = 0,
                Top = 0
            };

            // Apply a black border around the graph using BorderInfo
            graph.Border = new BorderInfo(BorderSide.All, 1f, Color.Black);

            // Create a horizontal blue line in the middle of the graph
            // Line constructor expects a float[] with the coordinates
            var blueLine = new Line(new float[] { 0f, 250f, 300f, 250f });
            blueLine.GraphInfo.Color = Color.Blue;      // stroke colour
            blueLine.GraphInfo.LineWidth = 2f;           // line thickness

            // Add the line to the graph's shape collection
            graph.Shapes.Add(blueLine);

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
