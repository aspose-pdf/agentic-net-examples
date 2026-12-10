// Create PDF with Violet Dashed Line in a Graph
//
// Demonstrates how to generate a PDF, add a 300 × 250 graph, draw a violet line with a dash pattern
// (11,3) inside the graph, and save the document as a PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "VioletDashLine113.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 300 × 250 and position it (lower‑left at (50,500))
            var graph = new Graph(300, 250)
            {
                Left = 50,
                Top = 500
            };

            // Violet line with dash pattern 11 3 and width 2
            var line = new Line(new float[] { 0, 0, 300, 250 });
            line.GraphInfo.Color = Color.Violet;
            line.GraphInfo.LineWidth = 2;
            line.GraphInfo.DashArray = new int[] { 11, 3 };

            // Add the line to the graph
            graph.Shapes.Add(line);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
