// Add Teal Dashed Line to a PDF Graph
//
// Demonstrates how to create a PDF, add a 250×350 graph, draw a teal line with a dash pattern and
// phase offset, and save the document.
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
        const string outputPath = "TealDashPhase5Line.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 250 × 350 points
            var graph = new Graph(250.0, 350.0)
            {
                Left = 50,   // X position on the page
                Top = 500    // Y position on the page (from bottom)
            };

            // Create a teal line with dash phase 5
            var line = new Line(new float[] { 20, 20, 230, 20 }); // line from (20,20) to (230,20) inside the graph
            line.GraphInfo.Color = Color.Teal;          // stroke colour
            line.GraphInfo.LineWidth = 1;               // thickness
            line.GraphInfo.DashArray = new int[] { 6, 3 }; // dash pattern (6 pt dash, 3 pt gap)
            line.GraphInfo.DashPhase = 5;              // phase offset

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
