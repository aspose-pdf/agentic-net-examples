// Add Maroon Line Shape to PDF
//
// Shows how to create a PDF document, add a Graph, draw a line shape with maroon color, and save
// the file using Aspose.Pdf.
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
        const string outputPath = "output.pdf";

        using (var doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a Graph that spans the whole page – a Graph is a BaseParagraph
            var graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);

            // Create a line shape. The constructor expects a float array with the coordinates.
            var line = new Line(new float[] { 100f, 500f, 400f, 500f });

            // Styling is done via the GraphInfo property of the shape.
            line.GraphInfo.Color = Color.FromRgb(0.5f, 0f, 0f); // maroon
            line.GraphInfo.LineWidth = 2f; // thickness

            // Add the line to the graph and the graph to the page.
            graph.Shapes.Add(line);
            page.Paragraphs.Add(graph);

            // Save the PDF file.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
