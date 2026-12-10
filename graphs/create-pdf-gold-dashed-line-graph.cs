// Create PDF with Gold Dashed Line Graph
//
// Demonstrates how to generate a PDF, add a 250×400 graph, draw a gold line with a 9‑1 dash
// pattern, and save the document as GoldDashLine.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal
        using (var doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a graph of size 250 × 400 points (width, height)
            var graph = new Graph(250.0, 400.0)
            {
                // Position the graph on the page. "Top" is measured from the top edge of the page.
                Left = 50,
                Top = page.PageInfo.Height - 750 // 750 is the Y‑coordinate of the top edge in the original rectangle
            };

            // Create a gold line that fills the whole graph. Coordinates are relative to the graph.
            var line = new Line(new float[] { 0, 0, 250, 400 });
            // Use FromArgb because FromRgb expects values in the range 0..1.
            line.GraphInfo.Color = Color.FromArgb(255, 255, 215, 0); // gold color (A,R,G,B)
            line.GraphInfo.DashArray = new int[] { 9, 1 };      // dash pattern: 9 units on, 1 unit off

            // Add the line to the graph
            graph.Shapes.Add(line);

            // Add the graph to the page's content
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file
            doc.Save("GoldDashLine.pdf");
        }

        Console.WriteLine("PDF created: GoldDashLine.pdf");
    }
}
