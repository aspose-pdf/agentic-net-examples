// Create Graph with Dashed Lines in PDF
//
// Demonstrates adding a 350×350 graph with a border to a PDF, drawing two lines with different dash
// patterns, and saving the document as TwoSimpleDashLines.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "TwoSimpleDashLines.pdf";

        using (Document doc = new Document())
        {
            // Add a new page
            Page page = doc.Pages.Add();

            // Create a 350×350 graph with a 1‑point border
            Graph graph = new Graph(350, 350)
            {
                Left = 0,
                Top = 0,
                Border = new BorderInfo(BorderSide.All, 1)
            };

            // First line: dash pattern 1 1
            Line line1 = new Line(new float[] { 10, 300, 340, 300 });
            line1.GraphInfo.Color = Color.Black;
            line1.GraphInfo.DashArray = new int[] { 1, 1 };

            // Second line: dash pattern 2 2
            Line line2 = new Line(new float[] { 10, 250, 340, 250 });
            line2.GraphInfo.Color = Color.Black;
            line2.GraphInfo.DashArray = new int[] { 2, 2 };

            // Add lines to the graph
            graph.Shapes.Add(line1);
            graph.Shapes.Add(line2);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved '{outputPath}'.");
    }
}
