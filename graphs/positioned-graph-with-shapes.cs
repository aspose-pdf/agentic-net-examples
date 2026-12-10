// Create Positioned Graph with Shapes in PDF
//
// Demonstrates how to add a Graph object at a specific location on a PDF page, populate it with
// rectangle, ellipse, and line shapes, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "PositionedGraphShapes.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 200x200 points and position it at (250,100)
            var graph = new Graph(200.0, 200.0)
            {
                Left = 250.0,
                Top = 100.0
            };

            // Light gray rectangle inside the graph
            Aspose.Pdf.Drawing.Rectangle rect = new Aspose.Pdf.Drawing.Rectangle(10f, 10f, 180f, 180f);
            rect.GraphInfo.FillColor = Color.LightGray;
            graph.Shapes.Add(rect);

            // Light blue ellipse inside the rectangle
            var ellipse = new Ellipse(50.0, 50.0, 100.0, 100.0);
            ellipse.GraphInfo.FillColor = Color.LightBlue;
            graph.Shapes.Add(ellipse);

            // Dark red diagonal line across the graph
            var line = new Line(new float[] { 0f, 0f, 200f, 200f });
            line.GraphInfo.Color = Color.DarkRed;
            line.GraphInfo.LineWidth = 2f;
            graph.Shapes.Add(line);

            // Place the graph on the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}