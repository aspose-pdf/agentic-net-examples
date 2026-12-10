// Add Olive Dashed Line to PDF Graph
//
// Demonstrates creating a PDF, adding a 400×250 graph, drawing an olive-colored line with a dash
// pattern and dash phase of 14, and saving the document.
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
        const string outputPath = "OliveDashPhase14Line.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph (drawing canvas) of size 400 × 250 points
            var graph = new Graph(400, 250)
            {
                Left = 50,               // position from the left edge of the page
                Top = 500,               // position from the bottom edge of the page
                Title = new TextFragment("Sample Graph")
            };

            // Create an olive line with dash pattern 5 on / 3 off and dash phase 14
            var line = new Line(new float[] { 0, 125, 400, 125 }); // horizontal line inside the graph
            line.GraphInfo.Color = Color.FromRgb(0.5, 0.5, 0);      // olive color
            line.GraphInfo.DashArray = new int[] { 5, 3 };        // dash pattern
            line.GraphInfo.DashPhase = 14;                       // dash phase

            // Add the line to the graph's shape collection
            graph.Shapes.Add(line);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
